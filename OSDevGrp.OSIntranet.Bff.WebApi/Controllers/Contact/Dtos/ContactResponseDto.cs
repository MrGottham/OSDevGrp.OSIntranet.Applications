using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class ContactResponseDto : ContactDto
{
    [Required]
    public required IReadOnlyCollection<StaticTextDto> StaticTexts { get; init; } = [];

    internal static ContactResponseDto Map(ContactResponse response)
    {
        return new ContactResponseDto
        {
            ExternalIdentifier = response.Contact.ExternalIdentifier,
            DisplayName = response.Contact.Name.DisplayName,
            GivenName = response.Contact.Name.GivenName,
            MiddleName = response.Contact.Name.MiddleName,
            Surname = response.Contact.Name.Surname,
            FullName = response.Contact.Name.FullName,
            PrimaryPhone = response.Contact.PrimaryPhone,
            SecondaryPhone = response.Contact.SecondaryPhone,
            HomePhone = response.Contact.HomePhone,
            MobilePhone = response.Contact.MobilePhone,
            MailAddress = response.Contact.MailAddress,
            Birthday = MapBirthday(response.Contact.Birthday, response.DynamicTexts.Birthday, response.DynamicTexts.Age),
            UpcomingBirthday = MapBirthday(response.Contact.UpcomingBirthday, response.DynamicTexts.UpcomingBirthday, response.DynamicTexts.UpcomingAge),
            StaticTexts = response.StaticTexts.Select(StaticTextDto.Map).ToArray()
        };
    }
}