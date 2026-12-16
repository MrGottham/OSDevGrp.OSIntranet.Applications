using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Logic.DynamicText;

internal class ContactTexts : DynamicTextsBase<ContactModel>, IContactTexts
{
    #region Constructor

    public ContactTexts(ContactModel model, IValueDisplayer? birthday, IValueDisplayer? age, IValueDisplayer? upcomingBirthday, IValueDisplayer? upcomingAge, IFormatProvider formatProvider)
        : base(model, formatProvider)
    {
        Birthday = birthday;
        Age = age;
        UpcomingBirthday = upcomingBirthday;
        UpcomingAge = upcomingAge;
    }

    #endregion

    #region Properties

    public IValueDisplayer? Birthday { get; }

    public IValueDisplayer? Age { get; }

    public IValueDisplayer? UpcomingBirthday { get; }

    public IValueDisplayer? UpcomingAge { get; }

    #endregion
}