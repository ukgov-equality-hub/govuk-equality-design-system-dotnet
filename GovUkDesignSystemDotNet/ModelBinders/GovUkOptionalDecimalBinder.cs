using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GovUkDesignSystemDotNet;

public class GovUkOptionalDecimalBinder: IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        GovUkOptionalDecimalErrorTextAttribute errorTextAttribute = bindingContext.ModelMetadata.ValidatorMetadata.OfType<GovUkOptionalDecimalErrorTextAttribute>().SingleOrDefault();
        if (errorTextAttribute == null)
        {
            throw new Exception($"When using the {nameof(GovUkOptionalDecimalBinder)} you must also provide a {nameof(GovUkOptionalDecimalErrorTextAttribute)} attribute and ensure that you register {nameof(GovUkDataBindingErrorTextProvider)} in your application's Startup.ConfigureServices method.");
        }

        string modelName = bindingContext.ModelName;

        if (!bindingContext.ModelMetadata.IsReferenceOrNullableType)
        {
            throw new ArgumentException($"This property should be nullable, " +
                                        $"but property [{modelName}] on type [{bindingContext.ModelMetadata.ContainerType.FullName}] is not");
        }

        ValueProviderResult valueProviderResult = bindingContext.ValueProvider.GetValue(modelName);

        // Check whether a value was sent to us in the request at all
        if (valueProviderResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        if (valueProviderResult.Length > 1)
        {
            throw new ArgumentException(
                $"This property should only be able to send 1 value at a time, " +
                $"but we just received [{valueProviderResult.Length}] values [{String.Join(", ", valueProviderResult.ToArray())}] " +
                $"for property [{modelName}] on type [{bindingContext.ModelMetadata.ContainerType.FullName}]"
            );
        }

        bindingContext.ModelState.SetModelValue(modelName, valueProviderResult);

        string value = valueProviderResult.FirstValue;

        // Return if the value is empty
        if (string.IsNullOrEmpty(value))
        {
            bindingContext.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        // Ensure that the value is a number
        if (!decimal.TryParse(value, CultureInfo.InvariantCulture, out decimal decimalValue))
        {
            bindingContext.ModelState.TryAddModelError(modelName, $"{errorTextAttribute.NameAtStartOfSentence} must be a number");
            return Task.CompletedTask;
        }

        bindingContext.Result = ModelBindingResult.Success(decimalValue);
        return Task.CompletedTask;
    }
}

public class GovUkOptionalDecimalErrorTextAttribute : GovUkErrorTextBaseAttribute
{
    public GovUkOptionalDecimalErrorTextAttribute(string nameAtStartOfSentence)
    {
        if (string.IsNullOrEmpty(nameAtStartOfSentence))
        {
            throw new ArgumentNullException("GovUkOptionalDecimalErrorTextAttribute: nameAtStartOfSentence cannot be null or empty");
        }
        NameAtStartOfSentence = nameAtStartOfSentence;
    }

    /// <summary>
    /// The name as it would appear at the start of a sentence
    /// <br/>e.g. "[Full name] must be 2 characters or more"
    /// <br/>e.g. "[Median age] must be a number"
    /// </summary>
    public string NameAtStartOfSentence { get; private set; }
}
