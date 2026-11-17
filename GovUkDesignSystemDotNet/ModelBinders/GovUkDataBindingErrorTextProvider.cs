using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace GovUkDesignSystemDotNet;

/// <summary>
/// This class ensures that any attributes required by the GovUk custom model binders are available in the binding
/// context's ValidatorMetadata property.
/// </summary>
public class GovUkDataBindingErrorTextProvider : IValidationMetadataProvider
{
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        foreach (var attribute in context.Attributes.OfType<GovUkErrorTextBaseAttribute>())
        {
            context.ValidationMetadata.ValidatorMetadata.Add(attribute);
        }
    }
}

/// <summary>
/// Abstract base class for all attributes that hold data binding error text
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public abstract class GovUkErrorTextBaseAttribute : Attribute;
