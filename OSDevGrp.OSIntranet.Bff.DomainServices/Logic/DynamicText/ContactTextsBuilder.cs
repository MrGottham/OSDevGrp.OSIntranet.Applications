using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Logic.StaticText;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Logic.DynamicText;

internal class ContactTextsBuilder : DynamicTextsBuilderBase<ContactModel, IContactTexts>, IContactTextsBuilder
{
    #region Constructor

    public ContactTextsBuilder(IStaticTextProvider staticTextProvider)
        : base(staticTextProvider)
    {
    }

    #endregion

    #region Methods

    public override async Task<IContactTexts> BuildAsync(ContactModel model, IFormatProvider formatProvider, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(formatProvider);

        Task<(IValueDisplayer Date, IValueDisplayer Age)?> buildBirthdayTask = CreateDateAndAgeDisplayersAsync(StaticTextKey.DateOfBirth, model.Birthday, formatProvider, cancellationToken);
        Task<(IValueDisplayer Date, IValueDisplayer Age)?> buildUpcomingBirthdayTask = CreateDateAndAgeDisplayersAsync(StaticTextKey.UpcomingBirthday, model.UpcomingBirthday, formatProvider, cancellationToken);

        await Task.WhenAll(buildBirthdayTask, buildUpcomingBirthdayTask);

        (IValueDisplayer Date, IValueDisplayer Age)? birthday = await buildBirthdayTask;
        (IValueDisplayer Date, IValueDisplayer Age)? upcomingBirthday = await buildUpcomingBirthdayTask;

        return new ContactTexts(model, birthday?.Date, birthday?.Age, upcomingBirthday?.Date, upcomingBirthday?.Age, formatProvider);
    }

    private async Task<(IValueDisplayer Date, IValueDisplayer Age)?> CreateDateAndAgeDisplayersAsync(StaticTextKey dateStaticTextKey, BirthdayModel? birthday, IFormatProvider formatProvider, CancellationToken cancellationToken)
    {
        if (birthday is null)
        {
            return null;
        }

        IValueDisplayer date = await GetValueDisplayerAsync(dateStaticTextKey, dateStaticTextKey.DefaultArguments(), birthday.Birthday, formatProvider, (value, fp) => value.ToString("D", fp), cancellationToken);

        string ageAndYears = await StaticTextProvider.GetStaticTextAsync(StaticTextKey.AgeAndYears, [birthday.Age], formatProvider, cancellationToken);
        IValueDisplayer age = await GetValueDisplayerAsync(StaticTextKey.Age, StaticTextKey.Age.DefaultArguments(), ageAndYears, formatProvider, (value, _) => value, cancellationToken);

        return (date, age);
    }

    #endregion
}