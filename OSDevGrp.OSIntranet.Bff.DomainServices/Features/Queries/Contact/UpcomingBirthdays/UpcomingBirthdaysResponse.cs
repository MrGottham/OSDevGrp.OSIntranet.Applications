using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;

public class UpcomingBirthdaysResponse : PageResponseBase
{
    #region Constructor

    public UpcomingBirthdaysResponse(IReadOnlyCollection<UpcomingBirthdayEntry> upcomingBirthdays, IReadOnlyDictionary<StaticTextKey, string> staticTexts)
        : base(staticTexts)
    {
        UpcomingBirthdays = upcomingBirthdays;
    }

    #endregion

    #region Properties

    public IReadOnlyCollection<UpcomingBirthdayEntry> UpcomingBirthdays { get; }

    #endregion
}