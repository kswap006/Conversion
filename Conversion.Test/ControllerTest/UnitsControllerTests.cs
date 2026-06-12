using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UnitConversion.API.Controllers;
using UnitConversion.API.Models;
using UnitConversion.API.Services;

namespace UnitConversion.API.Tests.Controllers;

[TestFixture]
public class UnitsControllerTests
{
    private Mock<IConversionService> _conversionServiceMock;
    private Mock<ILogger<UnitsController>> _loggerMock;
    private UnitsController _controller;
    
    [SetUp]
    public void Setup()
    {
        _conversionServiceMock = new Mock<IConversionService>();
        _loggerMock = new Mock<ILogger<UnitsController>>();

        _controller = new UnitsController(
            _conversionServiceMock.Object,
            _loggerMock.Object);
    }

    [Test]
    public void Constructor_NullConversionService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new UnitsController(
                null!,
                _loggerMock.Object));
    }

    [Test]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new UnitsController(
                _conversionServiceMock.Object,
                null!));
    }

    [Test]
    public void GetAllUnits_ReturnsOkResult()
    {
        // Arrange
        var units = new List<UnitListResponse>
    {
        new()
        {
            Category = "Length",
            Units = new List<UnitInfo>
            {
                new()
                {
                    Code = "m",
                    Name = "Meter",
                    Symbol = "m"
                },
                new()
                {
                    Code = "km",
                    Name = "Kilometer",
                    Symbol = "km"
                }
            }
        }
    };

        _conversionServiceMock
            .Setup(x => x.GetAllUnits())
            .Returns(units);

        // Act
        var result = _controller.GetAllUnits();

        // Assert
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.EqualTo(units));
    }

    [Test]
    public void GetAllUnits_WhenExceptionOccurs_ReturnsInternalServerError()
    {
        // Arrange
        _conversionServiceMock
            .Setup(x => x.GetAllUnits())
            .Throws(new Exception("Unexpected error"));

        // Act
        var result = _controller.GetAllUnits();

        // Assert
        Assert.That(result.Result, Is.TypeOf<ObjectResult>());

        var objectResult = (ObjectResult)result.Result!;

        Assert.That(
            objectResult.StatusCode,
            Is.EqualTo(StatusCodes.Status500InternalServerError));
    }

    [Test]
    public void GetUnitsByCategory_ValidCategory_ReturnsOkResult()
    {
        // Arrange
        var category = "Length";

        var units = new List<UnitInfo>
    {
        new()
        {
            Code = "m",
            Name = "Meter",
            Symbol = "m"
        },
        new()
        {
            Code = "km",
            Name = "Kilometer",
            Symbol = "km"
        }
    };

        _conversionServiceMock
            .Setup(x => x.GetUnitsByCategory(category))
            .Returns(units);

        // Act
        var result = _controller.GetUnitsByCategory(category);

        // Assert
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.EqualTo(units));
    }

    [Test]
    public void GetUnitsByCategory_InvalidCategory_ReturnsBadRequest()
    {
        // Arrange
        var category = "InvalidCategory";

        _conversionServiceMock
            .Setup(x => x.GetUnitsByCategory(category))
            .Throws(new ConversionException("Unknown category"));

        // Act
        var result = _controller.GetUnitsByCategory(category);

        // Assert
        Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());

        var badRequest = (BadRequestObjectResult)result.Result!;

        Assert.That(
            badRequest.StatusCode,
            Is.EqualTo(StatusCodes.Status400BadRequest));
    }

    [Test]
    public void GetUnitsByCategory_WhenUnexpectedException_ReturnsInternalServerError()
    {
        // Arrange
        var category = "Length";

        _conversionServiceMock
            .Setup(x => x.GetUnitsByCategory(category))
            .Throws(new Exception("Database unavailable"));

        // Act
        var result = _controller.GetUnitsByCategory(category);

        // Assert
        Assert.That(result.Result, Is.TypeOf<ObjectResult>());

        var objectResult = (ObjectResult)result.Result!;

        Assert.That(
            objectResult.StatusCode,
            Is.EqualTo(StatusCodes.Status500InternalServerError));
    }
}