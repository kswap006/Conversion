using Moq;
using NUnit.Framework;
using UnitConversion.API.Models;
using UnitConversion.API.Services;

namespace UnitConversion.API.Tests.Services;

[TestFixture]
public class ConversionServiceTests
{
    private Mock<IUnitRepository> _repositoryMock;
    private ConversionService _service;

    [SetUp]
    public void Setup()
    {
        _repositoryMock = new Mock<IUnitRepository>();
        _service = new ConversionService(_repositoryMock.Object);
    }

    [Test]
    public void Constructor_NullRepository_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ConversionService(null!));
    }

    [Test]
    public void Convert_NullRequest_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _service.Convert(null!));
    }

    [Test]
    public void Convert_UnknownSourceUnit_ThrowsConversionException()
    {
        var request = new ConversionRequest
        {
            Value = 10,
            FromUnit = "xyz",
            ToUnit = "m"
        };

        _repositoryMock
            .Setup(x => x.GetUnit("xyz"))
            .Returns((Unit?)null);

        var ex = Assert.Throws<ConversionException>(() =>
            _service.Convert(request));

        Assert.That(ex!.Message, Does.Contain("Unknown unit"));
    }

    [Test]
    public void Convert_UnknownTargetUnit_ThrowsConversionException()
    {
        var request = new ConversionRequest
        {
            Value = 10,
            FromUnit = "m",
            ToUnit = "xyz"
        };

        _repositoryMock
            .Setup(x => x.GetUnit("m"))
            .Returns(new Unit
            {
                Code = "m",
                Name = "Meter",
                Symbol = "m",
                Category = ConversionCategory.Length,
                ConversionFactor = 1m
            });

        _repositoryMock
            .Setup(x => x.GetUnit("xyz"))
            .Returns((Unit?)null);

        var ex = Assert.Throws<ConversionException>(() =>
            _service.Convert(request));

        Assert.That(ex!.Message, Does.Contain("Unknown unit"));
    }

    [Test]
    public void Convert_DifferentCategories_ThrowsConversionException()
    {
        var request = new ConversionRequest
        {
            Value = 10,
            FromUnit = "m",
            ToUnit = "kg"
        };

        _repositoryMock.Setup(x => x.GetUnit("m"))
            .Returns(new Unit
            {
                Code = "m",
                Name = "Meter",
                Symbol = "m",
                Category = ConversionCategory.Length,
                ConversionFactor = 1
            });

        _repositoryMock.Setup(x => x.GetUnit("kg"))
            .Returns(new Unit
            {
                Code = "kg",
                Name = "Kilogram",
                Symbol = "kg",
                Category = ConversionCategory.Weight,
                ConversionFactor = 1
            });

        Assert.Throws<ConversionException>(() =>
            _service.Convert(request));
    }

    [Test]
    public void Convert_Length_MeterToKilometer_ReturnsExpectedValue()
    {
        var request = new ConversionRequest
        {
            Value = 1000,
            FromUnit = "m",
            ToUnit = "km"
        };

        _repositoryMock.Setup(x => x.GetUnit("m"))
            .Returns(new Unit
            {
                Code = "m",
                Name = "Meter",
                Symbol = "m",
                Category = ConversionCategory.Length,
                ConversionFactor = 1
            });

        _repositoryMock.Setup(x => x.GetUnit("km"))
            .Returns(new Unit
            {
                Code = "km",
                Name = "Kilometer",
                Symbol = "km",
                Category = ConversionCategory.Length,
                ConversionFactor = 1000
            });

        var result = _service.Convert(request);

        Assert.That(result.Result, Is.EqualTo(1m));
        Assert.That(result.Category, Is.EqualTo("Length"));
    }

    [Test]
    public void Convert_Temperature_CelsiusToFahrenheit_ReturnsExpectedValue()
    {
        var request = new ConversionRequest
        {
            Value = 100,
            FromUnit = "C",
            ToUnit = "F"
        };

        _repositoryMock.Setup(x => x.GetUnit("C"))
            .Returns(new Unit
            {
                Code = "C",
                Name = "Celsius",
                Symbol = "°C",
                Category = ConversionCategory.Temperature,
                ConversionFactor = 1
            });

        _repositoryMock.Setup(x => x.GetUnit("F"))
            .Returns(new Unit
            {
                Code = "F",
                Name = "Fahrenheit",
                Symbol = "°F",
                Category = ConversionCategory.Temperature,
                ConversionFactor = 1
            });

        var result = _service.Convert(request);

        Assert.That(result.Result, Is.EqualTo(212m));
    }

    [Test]
    public void GetUnitsByCategory_InvalidCategory_ThrowsConversionException()
    {
        Assert.Throws<ConversionException>(() =>
            _service.GetUnitsByCategory("InvalidCategory"));
    }

    [Test]
    public void GetUnitsByCategory_ValidCategory_ReturnsUnits()
    {
        _repositoryMock
            .Setup(x => x.GetUnitsByCategory(ConversionCategory.Length))
            .Returns(new List<Unit>
            {
                new()
                {
                    Code = "m",
                    Name = "Meter",
                    Symbol = "m",
                    Category = ConversionCategory.Length,
                    ConversionFactor = 1
                }
            });

        var result = _service.GetUnitsByCategory("Length");

        Assert.That(result.Count(), Is.EqualTo(1));
        Assert.That(result.First().Code, Is.EqualTo("m"));
    }

    [Test]
    public void GetAllUnits_ReturnsCategories()
    {
        _repositoryMock
            .Setup(x => x.GetAvailableCategories())
            .Returns(new[]
            {
                ConversionCategory.Length
            });

        _repositoryMock
            .Setup(x => x.GetUnitsByCategory(ConversionCategory.Length))
            .Returns(new List<Unit>
            {
                new()
                {
                    Code = "m",
                    Name = "Meter",
                    Symbol = "m",
                    Category = ConversionCategory.Length,
                    ConversionFactor = 1
                }
            });

        var result = _service.GetAllUnits();

        Assert.That(result.Count(), Is.EqualTo(1));
        Assert.That(result.First().Category, Is.EqualTo("Length"));
    }
}