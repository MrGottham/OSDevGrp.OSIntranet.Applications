using OSDevGrp.OSIntranet.Bff.WebApi.Shared;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public abstract class ContactIdentificationDtoBase
{
    [Required]
    [MinLength(ValidationValues.ContactExternalIdentifierMinLength)]
    [MaxLength(ValidationValues.ContactExternalIdentifierMaxLength)]
    public required string ExternalIdentifier { get; init; }
}