using OSDevGrp.OSIntranet.Bff.WebApi.Shared;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class ContactNameDto : ContactIdentificationDtoBase
{
    [Required]
    [MinLength(ValidationValues.DisplayNameMinLength)]
    [MaxLength(ValidationValues.DisplayNameMaxLength)]
    public required string DisplayName { get; init; }

    [MinLength(ValidationValues.GivenNameMinLength)]
    [MaxLength(ValidationValues.GivenNameMaxLength)]
    public string? GivenName { get; init; }

    [MinLength(ValidationValues.MiddleNameMinLength)]
    [MaxLength(ValidationValues.MiddleNameMaxLength)]
    public string? MiddleName { get; init; }

    [MinLength(ValidationValues.SurnameMinLength)]
    [MaxLength(ValidationValues.SurnameMaxLength)]
    public string? Surname { get; init; }

    [MinLength(ValidationValues.FullNameMinLength)]
    [MaxLength(ValidationValues.FullNameMaxLength)]
    public string? FullName { get; init; }

    internal static ContactNameDto Map(ContactModel contact)
    {
        return new ContactNameDto
        {
            ExternalIdentifier = contact.ExternalIdentifier,
            DisplayName = contact.Name.DisplayName,
            GivenName = contact.Name.GivenName,
            MiddleName = contact.Name.MiddleName,
            Surname = contact.Name.Surname,
            FullName = contact.Name.FullName
        };
    }
}