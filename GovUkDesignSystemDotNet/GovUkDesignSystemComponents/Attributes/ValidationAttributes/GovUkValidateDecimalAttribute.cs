using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace GovUkDesignSystemDotNet;

[AttributeUsage(AttributeTargets.Property)]
public class GovUkValidateDecimalAttribute: ValidationAttribute
{
    private readonly string _nameAtStartOfSentence;

    private decimal? _minimumValue;
    public double MinimumValue
    {
        get => _minimumValue.HasValue ? (double) _minimumValue : double.MinValue;
        set => _minimumValue = (decimal?) value;
    }
    
    private decimal? _maximumValue;
    public double MaximumValue
    {
        get => _maximumValue.HasValue ? (double) _maximumValue : double.MaxValue;
        set => _maximumValue = (decimal?) value;
    }
    
    private int? _maximumDecimalPlaces;
    public int MaximumDecimalPlaces
    {
        get => _maximumDecimalPlaces.HasValue ? _maximumDecimalPlaces.Value : int.MaxValue;
        set => _maximumDecimalPlaces = value;
    }

    public GovUkValidateDecimalAttribute(string nameAtStartOfSentence)
    {
        _nameAtStartOfSentence = nameAtStartOfSentence;
    }
    
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (!_minimumValue.HasValue && !_maximumValue.HasValue && !_maximumDecimalPlaces.HasValue)
        {
            string modelName = validationContext.MemberName;
            throw new ArgumentException($"When using the {nameof(GovUkValidateDecimalAttribute)} you must specify either a minimum or maximum value, or maximum decimal places, " +
                                        $"but property [{modelName}] doesn't set any of these values");
        }
        
        if (value == null)
        {
            // To enforce the value is not null, use the GovUkValidateRequiredAttribute
            return ValidationResult.Success;
        }
        
        if (value is not decimal decimalValue)
        {
            // This error will normally be caught by the GovUkOptionalDecimalBinder
            string errorMessage = $"{_nameAtStartOfSentence} must be a number";
            return new ValidationResult(errorMessage);
        }
        
        if (_minimumValue.HasValue && _maximumValue.HasValue)
        {
            if (decimalValue < _minimumValue || decimalValue > _maximumValue)
            {
                string errorMessage = $"{_nameAtStartOfSentence} must be between {_minimumValue} and {_maximumValue}";
                return new ValidationResult(errorMessage);
            }
        }
        else if (_minimumValue.HasValue)
        {
            if (decimalValue < _minimumValue)
            {
                string errorMessage = $"{_nameAtStartOfSentence} must be greater than {_minimumValue}";
                return new ValidationResult(errorMessage);
            }
        }
        else if (_maximumValue.HasValue)
        {
            if (decimalValue > _maximumValue)
            {
                string errorMessage = $"{_nameAtStartOfSentence} must be less than {_maximumValue}";
                return new ValidationResult(errorMessage);
            }
        }
        
        if (_maximumDecimalPlaces.HasValue)
        {
            string[] decimalStringParts = decimalValue.ToString(CultureInfo.InvariantCulture).Split('.');
            
            if (decimalStringParts.Length == 2 && decimalStringParts[1].Length > _maximumDecimalPlaces)
            {
                string errorMessage = $"{_nameAtStartOfSentence} must have no more than {_maximumDecimalPlaces} decimal places";
                return new ValidationResult(errorMessage);
            }
        }
        
        return ValidationResult.Success;
    }
}
