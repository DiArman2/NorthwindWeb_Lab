using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace NorthwindWeb.Helpers;

// Asigna mensajes en español a los atributos de validación que no definen uno propio.
// Cubre los [StringLength] del scaffold y los [Required] implícitos de los campos no anulables.
public class SpanishValidationMetadataProvider : IValidationMetadataProvider
{
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        // Tipos valor no anulables (bool, short, decimal...): MVC crea por su cuenta un
        // [Required] para el cliente con mensaje en inglés; se agrega aquí uno en español.
        var type = context.Key.ModelType;
        if (context.Key.MetadataKind == ModelMetadataKind.Property
            && type.IsValueType && Nullable.GetUnderlyingType(type) == null
            && !context.ValidationMetadata.ValidatorMetadata.OfType<RequiredAttribute>().Any())
        {
            context.ValidationMetadata.ValidatorMetadata.Add(new RequiredAttribute());
        }

        foreach (var attribute in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
        {
            if (!string.IsNullOrEmpty(attribute.ErrorMessage) || attribute.ErrorMessageResourceType != null)
                continue;

            // {0} = nombre visible del campo; {1} y {2} = límites del atributo
            attribute.ErrorMessage = attribute switch
            {
                RequiredAttribute => "El campo {0} es obligatorio.",
                StringLengthAttribute { MinimumLength: > 0 } => "El campo {0} debe tener entre {2} y {1} caracteres.",
                StringLengthAttribute => "El campo {0} admite como máximo {1} caracteres.",
                MaxLengthAttribute => "El campo {0} admite como máximo {1} caracteres.",
                MinLengthAttribute => "El campo {0} debe tener al menos {1} caracteres.",
                RangeAttribute => "El campo {0} debe estar entre {1} y {2}.",
                RegularExpressionAttribute => "El campo {0} no tiene un formato válido.",
                EmailAddressAttribute => "El campo {0} no es un correo electrónico válido.",
                PhoneAttribute => "El campo {0} no es un teléfono válido.",
                UrlAttribute => "El campo {0} no es una dirección web válida.",
                _ => attribute.ErrorMessage
            };
        }
    }
}
