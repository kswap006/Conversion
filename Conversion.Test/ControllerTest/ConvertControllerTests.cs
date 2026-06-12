using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using UnitConversion.API.Controllers;
using UnitConversion.API.Models;
using UnitConversion.API.Services;

namespace UnitConversion.API.Tests.Controllers;

[TestFixture]
public class ConvertControllerTests
{
    private Mock<IConversionService> _conversionServiceMock;
    private Mock<ILogger<ConvertController>> _loggerMock;
    private ConvertController _controller;

    [SetUp]
    public void Setup()
    {
        _conversionServiceMock = new Mock<IConversionService>();
        _loggerMock = new Mock<ILogger<ConvertController>>();

        _controller = new ConvertController(
            _conversionServiceMock.Object,
            _loggerMock.Object);
    }

    [Test]
    public void Constructor_NullConversionService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ConvertController(
                null!,
                _loggerMock.Object));
    }

    [Test]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ConvertController(
                _conversionServiceMock.Object,
                null!));
    }

    [Test]
    public void Convert_ValidRequest_ReturnsOkResult()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            FromUnit = "m",
            ToUnit = "ft"
        };

        var response = new ConversionResponse
        {
            Value = 100,
            FromUnit = "m",
            ToUnit = "ft",
            Result = 328.084M,
            Category = "Length"
        };

        _conversionServiceMock
            .Setup(x => x.Convert(request))
            .Returns(response);

        // Act
        var result = _controller.Convert(request);

        // Assert
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());

        var okResult = (OkObjectResult)result.Result!;
        Assert.That(okResult.Value, Is.TypeOf<ConversionResponse>());

        var returnedResponse = (ConversionResponse)okResult.Value!;

        Assert.That(returnedResponse.Result, Is.EqualTo(328.084));
        Assert.That(returnedResponse.Category, Is.EqualTo("Length"));
    }

    [Test]
    public void Convert_WhenConversionException_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            FromUnit = "abc",
            ToUnit = "ft"
        };

        _conversionServiceMock
            .Setup(x => x.Convert(It.IsAny<ConversionRequest>()))
            .Throws(new ConversionException("Unknown unit"));

        // Act
        var result = _controller.Convert(request);

        // Assert
        Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());

        var badRequest = (BadRequestObjectResult)result.Result!;

        Assert.That(badRequest.StatusCode, Is.EqualTo(400));
    }

    [Test]
    public void Convert_WhenUnexpectedException_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            FromUnit = "m",
            ToUnit = "ft"
        };

        _conversionServiceMock
            .Setup(x => x.Convert(It.IsAny<ConversionRequest>()))
            .Throws(new Exception("Database unavailable"));

        // Act
        var result = _controller.Convert(request);

        // Assert
        Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());

        var badRequest = (BadRequestObjectResult)result.Result!;

        Assert.That(badRequest.StatusCode, Is.EqualTo(400));
    }
}