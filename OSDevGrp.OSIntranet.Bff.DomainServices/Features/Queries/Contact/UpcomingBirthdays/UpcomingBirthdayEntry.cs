using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;

public class UpcomingBirthdayEntry
{
    #region Constructor

    public UpcomingBirthdayEntry(ContactModel contact, IContactTexts contactTexts)
    {
        ArgumentNullException.ThrowIfNull(contactTexts);

        Contact = contact;
        Birthday = contactTexts.Birthday ?? throw new ArgumentNullException(nameof(contactTexts), "The birthday texts are missing.");
        Age = contactTexts.Age ?? throw new ArgumentNullException(nameof(contactTexts), "The age texts are missing.");
        UpcomingBirthday = contactTexts.UpcomingBirthday ?? throw new ArgumentNullException(nameof(contactTexts), "The upcoming birthday texts are missing.");
        UpcomingAge = contactTexts.UpcomingAge ?? throw new ArgumentNullException(nameof(contactTexts), "The upcoming age texts are missing.");
    }

    #endregion

    #region Properties

    public ContactModel Contact { get; }

    public IValueDisplayer Birthday { get; }

    public IValueDisplayer Age { get; }

    public IValueDisplayer UpcomingBirthday { get; }

    public IValueDisplayer UpcomingAge { get; }

    #endregion
}