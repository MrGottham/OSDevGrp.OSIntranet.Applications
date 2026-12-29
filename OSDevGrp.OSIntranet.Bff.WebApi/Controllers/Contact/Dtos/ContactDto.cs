using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;

public class ContactDto : ContactInfoDto
{
    public BirthdayDto? Birthday { get; init; }

    public BirthdayDto? UpcomingBirthday { get; init; }

    internal static ContactDto Map(ContactModel contact, IContactTexts dynamicTexts)
    {
        return new ContactDto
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
            MailAddress = contact.MailAddress,
            Birthday = MapBirthday(contact.Birthday, dynamicTexts.Birthday, dynamicTexts.Age),
            UpcomingBirthday = MapBirthday(contact.UpcomingBirthday, dynamicTexts.UpcomingBirthday, dynamicTexts.UpcomingAge)
        };
    }

    protected static BirthdayDto? MapBirthday(BirthdayModel? model, IValueDisplayer? birthday, IValueDisplayer? age)
    {
        if (model == null)
        {
            return null;
        }

        return BirthdayDto.Map(
            birthday ?? throw new InvalidOperationException("The birthday displayer is missing."),
            age ?? throw new InvalidOperationException("The age displayer is missing."));
    }
}