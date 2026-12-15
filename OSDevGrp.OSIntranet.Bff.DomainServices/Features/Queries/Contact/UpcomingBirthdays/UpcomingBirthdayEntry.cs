using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;

public class UpcomingBirthdayEntry
{
    #region Constructor

    public UpcomingBirthdayEntry(ContactModel contact, IValueDisplayer birthday, IValueDisplayer birthdayAge, IValueDisplayer upcomingBirthday, IValueDisplayer upcomingBirthdayAge)
    {
        Contact = contact;
        Birthday = birthday;
        BirthdayAge = birthdayAge;
        UpcomingBirthday = upcomingBirthday;
        UpcomingBirthdayAge = upcomingBirthdayAge;
    }

    #endregion

    #region Properties

    public ContactModel Contact { get; }

    public IValueDisplayer Birthday { get; }

    public IValueDisplayer BirthdayAge { get; }

    public IValueDisplayer UpcomingBirthday { get; }

    public IValueDisplayer UpcomingBirthdayAge { get; }

    #endregion
}