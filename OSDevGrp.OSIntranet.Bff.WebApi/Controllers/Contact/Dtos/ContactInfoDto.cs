using OSDevGrp.OSIntranet.Bff.WebApi.Shared;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class ContactInfoDto : ContactNameDto
{
    [MinLength(ValidationValues.PhoneNumberMinLength)]
    [MaxLength(ValidationValues.PhoneNumberMaxLength)]
    [RegularExpression(ValidationValues.PhoneNumberRegexPattern)]
    public string? PrimaryPhone { get; init; }

    [MinLength(ValidationValues.PhoneNumberMinLength)]
    [MaxLength(ValidationValues.PhoneNumberMaxLength)]
    [RegularExpression(ValidationValues.PhoneNumberRegexPattern)]
    public string? SecondaryPhone { get; init; }

    [MinLength(ValidationValues.PhoneNumberMinLength)]
    [MaxLength(ValidationValues.PhoneNumberMaxLength)]
    [RegularExpression(ValidationValues.PhoneNumberRegexPattern)]
    public string? HomePhone { get; init; }

    [MinLength(ValidationValues.PhoneNumberMinLength)]
    [MaxLength(ValidationValues.PhoneNumberMaxLength)]
    [RegularExpression(ValidationValues.PhoneNumberRegexPattern)]
    public string? MobilePhone { get; init; }

    [MinLength(ValidationValues.ContactMailAddressMinLength)]
    [MaxLength(ValidationValues.ContactMailAddressMaxLength)]
    [RegularExpression(ValidationValues.ContactMailAddressRegexPattern)]
    public string? MailAddress { get; init; }

    internal new static ContactInfoDto Map(ContactModel contact)
    {
        return new ContactInfoDto
        {
            ExternalIdentifier = contact.ExternalIdentifier,
            DisplayName = contact.Name.DisplayName,
            GivenName = contact.Name.GivenName,
            MiddleName = contact.Name.MiddleName,
            Surname = contact.Name.Surname,
            FullName = contact.Name.FullName,
            PrimaryPhone = contact.PrimaryPhone,
            SecondaryPhone = contact.SecondaryPhone,
            HomePhone = contact.HomePhone,
            MobilePhone = contact.MobilePhone,
            MailAddress = contact.MailAddress
        };
    }
}