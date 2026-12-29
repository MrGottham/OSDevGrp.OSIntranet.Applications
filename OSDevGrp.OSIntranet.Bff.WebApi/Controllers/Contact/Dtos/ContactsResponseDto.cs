using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared.Dtos;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class ContactsResponseDto
{
    [Required]
    public required IReadOnlyCollection<ContactInfoDto> Contacts { get; init; } = [];

    [Required]
    public required IReadOnlyCollection<StaticTextDto> StaticTexts { get; init; } = [];

    internal static ContactsResponseDto Map(ContactsResponse response)
    {
        return new ContactsResponseDto
        {
            Contacts = response.Contacts.Select(ContactInfoDto.Map).ToArray(),
            StaticTexts = response.StaticTexts.Select(StaticTextDto.Map).ToArray()
        };
    }
}