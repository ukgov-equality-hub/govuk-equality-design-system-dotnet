using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GovUkDesignSystemDotNet;

public class GovUkOptionalIntBinder: IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        GovUkOptionalIntErrorTextAttribute errorTextAttribute = bindingContext.ModelMetadata.ValidatorMetadata.OfType<GovUkOptionalIntErrorTextAttribute>().SingleOrDefault();
        if (errorTextAttribute == null)
        {
            throw new Exception($"When using the {nameof(GovUkOptionalIntBinder)} you must also provide a {nameof(GovUkOptionalIntErrorTextAttribute)} attribute and ensure that you register {nameof(GovUkDataBindingErrorTextProvider)} in your application's Startup.ConfigureServices method.");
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
        if (!double.TryParse(value, out _))
        {
            bindingContext.ModelState.TryAddModelError(modelName, $"{errorTextAttribute.NameAtStartOfSentence} must be a number");
            return Task.CompletedTask;
        }

        //Ensure that the value is an integer
        if (!int.TryParse(value, out int intValue))
        {
            bindingContext.ModelState.TryAddModelError(modelName, $"{errorTextAttribute.NameAtStartOfSentence} must be a whole number");
            return Task.CompletedTask;
        }

        bindingContext.Result = ModelBindingResult.Success(intValue);
        return Task.CompletedTask;
    }
}

public class GovUkOptionalIntErrorTextAttribute : GovUkErrorTextBaseAttribute
{
    public GovUkOptionalIntErrorTextAttribute(string nameAtStartOfSentence)
    {
        if (string.IsNullOrEmpty(nameAtStartOfSentence))
        {
            throw new ArgumentNullException("GovUkOptionalIntErrorTextAttribute: nameAtStartOfSentence cannot be null or empty");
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
