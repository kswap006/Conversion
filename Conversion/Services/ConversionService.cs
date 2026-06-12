using UnitConversion.API.Models;

namespace UnitConversion.API.Services;

/// <summary>
/// Implementation of the conversion service
/// </summary>
public class ConversionService : IConversionService
{
    private readonly IUnitRepository _unitRepository;

    /// <summary>
    /// Initializes a new instance of the ConversionService class
    /// </summary>
    /// <param name="unitRepository">The unit repository to use for retrieving unit definitions</param>
    /// <exception cref="ArgumentNullException">Thrown when unitRepository is null</exception>
    public ConversionService(IUnitRepository unitRepository)
    {
        _unitRepository = unitRepository ?? throw new ArgumentNullException(nameof(unitRepository));
    }

    /// <summary>
    /// Converts a value from one unit to another within the same category
    /// </summary>
    /// <param name="request">The conversion request containing the value and units</param>
    /// <returns>The conversion result with the converted value</returns>
    /// <exception cref="ConversionException">Thrown when units are invalid or incompatible</exception>
    public ConversionResponse Convert(ConversionRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var fromUnit = _unitRepository.GetUnit(request.FromUnit)
            ?? throw new ConversionException($"Unknown unit: {request.FromUnit}");

        var toUnit = _unitRepository.GetUnit(request.ToUnit)
            ?? throw new ConversionException($"Unknown unit: {request.ToUnit}");

        if (fromUnit.Category != toUnit.Category)
            throw new ConversionException(
                $"Cannot convert between {fromUnit.Category} and {toUnit.Category}. Units must be in the same category.");

        decimal result;

        if (fromUnit.Category == ConversionCategory.Temperature)
        {
            result = ConvertTemperature(request.Value, fromUnit.Code, toUnit.Code);
        }
        else
        {
            // Standard linear conversion: convert to base unit, then to target unit
            var valueInBaseUnit = request.Value * fromUnit.ConversionFactor;
            result = valueInBaseUnit / toUnit.ConversionFactor;
        }

        return new ConversionResponse
        {
            Value = request.Value,
            FromUnit = request.FromUnit,
            ToUnit = request.ToUnit,
            Result = Math.Round(result, 10), // Round to avoid floating point precision issues
            Category = fromUnit.Category.ToString()
        };
    }

    /// <summary>
    /// Gets all available units grouped by category
    /// </summary>
    /// <returns>A collection of unit list responses, one for each category</returns>
    public IEnumerable<UnitListResponse> GetAllUnits()
    {
        var categories = _unitRepository.GetAvailableCategories();

        return categories.Select(category => new UnitListResponse
        {
            Category = category.ToString(),
            Units = _unitRepository.GetUnitsByCategory(category)
                .Select(u => new UnitInfo { Code = u.Code, Name = u.Name, Symbol = u.Symbol })
        });
    }

    /// <summary>
    /// Gets all available units for a specific category
    /// </summary>
    /// <param name="category">The category name</param>
    /// <returns>A collection of units in the specified category</returns>
    /// <exception cref="ConversionException">Thrown when the category is unknown</exception>
    public IEnumerable<UnitInfo> GetUnitsByCategory(string category)
    {
        if (!Enum.TryParse<ConversionCategory>(category, ignoreCase: true, out var parsedCategory))
            throw new ConversionException($"Unknown category: {category}");

        return _unitRepository.GetUnitsByCategory(parsedCategory)
            .Select(u => new UnitInfo { Code = u.Code, Name = u.Name, Symbol = u.Symbol });
    }

    /// <summary>
    /// Converts a temperature value between different temperature scales
    /// </summary>
    /// <param name="value">The temperature value to convert</param>
    /// <param name="fromUnit">The source temperature unit (C, F, or K)</param>
    /// <param name="toUnit">The target temperature unit (C, F, or K)</param>
    /// <returns>The converted temperature value</returns>
    /// <exception cref="ConversionException">Thrown when an unknown temperature unit is provided</exception>
    private static decimal ConvertTemperature(decimal value, string fromUnit, string toUnit)
    {
        // Convert from source to Celsius
        decimal celsius = fromUnit switch
        {
            "C" => value,
            "F" => (value - 32) * 5 / 9,
            "K" => value - 273.15m,
            _ => throw new ConversionException($"Unknown temperature unit: {fromUnit}")
        };

        // Convert from Celsius to target
        return toUnit switch
        {
            "C" => celsius,
            "F" => celsius * 9 / 5 + 32,
            "K" => celsius + 273.15m,
            _ => throw new ConversionException($"Unknown temperature unit: {toUnit}")
        };
    }
}
