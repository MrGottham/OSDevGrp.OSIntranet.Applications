using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using System.ComponentModel.DataAnnotations;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class UpcomingBirthdayDto : ContactInfoDto
{
    [Required]
    public required BirthdayDto Birthday { get; init; }

    [Required]
    public required BirthdayDto UpcomingBirthday { get; init; }

    internal static UpcomingBirthdayDto Map(UpcomingBirthdayEntry entry)
    {
        return new UpcomingBirthdayDto
        {
            ExternalIdentifier = entry.Contact.ExternalIdentifier,
            DisplayName = entry.Contact.Name.DisplayName,
            GivenName = entry.Contact.Name.GivenName,
            MiddleName = entry.Contact.Name.MiddleName,
            Surname = entry.Contact.Name.Surname,
            FullName = entry.Contact.Name.FullName,
            PrimaryPhone = entry.Contact.PrimaryPhone,
            SecondaryPhone = entry.Contact.SecondaryPhone,
            HomePhone = entry.Contact.HomePhone,
            MobilePhone = entry.Contact.MobilePhone,
            MailAddress = entry.Contact.MailAddress,
            Birthday = BirthdayDto.Map(entry.Birthday, entry.Age),
            UpcomingBirthday = BirthdayDto.Map(entry.UpcomingBirthday, entry.UpcomingAge)
        };
    }
}