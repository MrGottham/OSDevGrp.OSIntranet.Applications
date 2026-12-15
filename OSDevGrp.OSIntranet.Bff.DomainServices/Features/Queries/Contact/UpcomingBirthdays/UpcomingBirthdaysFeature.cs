using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.Validation;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;

internal class UpcomingBirthdaysFeature : ExternalContactProviderFeatureBase<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse, IReadOnlyCollection<ContactModel>>
{
    #region Private variables

    private readonly IContactGateway _contactGateway;
    private readonly IStaticTextProvider _staticTextProvider;

    #endregion

    #region Constructor

    public UpcomingBirthdaysFeature(IPermissionChecker permissionChecker, IContactGateway contactGateway, IStaticTextProvider staticTextProvider)
        : base(permissionChecker, staticTextProvider)
    {
        _contactGateway = contactGateway;
        _staticTextProvider = staticTextProvider;
    }

    #endregion

    #region Methods

    public override async Task<UpcomingBirthdaysResponse> ExecuteAsync(UpcomingBirthdaysRequest request, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<ContactModel> contacts = (await _contactGateway.GetUpcomingBirthdaysAsync(request.WithinDays, cancellationToken)).ToArray();

        IReadOnlyDictionary<StaticTextKey, string> staticTexts = await GetStaticTextsAsync(request, contacts, cancellationToken);

        List<UpcomingBirthdayEntry> upcomingBirthdays = [];
        foreach (ContactModel contact in contacts)
        {
            // Entries without a birthday, an upcoming birthday or with ages outside the valid range are skipped.
            if (!IsValid(contact))
            {
                continue;
            }

            IFormatProvider formatProvider = request.FormatProvider;
            upcomingBirthdays.Add(new UpcomingBirthdayEntry(
                contact,
                new ValueDisplayer<DateOnly>(staticTexts[StaticTextKey.DateOfBirth], contact.Birthday!.Birthday, formatProvider, (value, fp) => value.ToString("D", fp)),
                await CreateAgeDisplayerAsync(staticTexts[StaticTextKey.Age], contact.Birthday!.Age, formatProvider, cancellationToken),
                new ValueDisplayer<DateOnly>(staticTexts[StaticTextKey.UpcomingBirthday], contact.UpcomingBirthday!.Birthday, formatProvider, (value, fp) => value.ToString("D", fp)),
                await CreateAgeDisplayerAsync(staticTexts[StaticTextKey.Age], contact.UpcomingBirthday!.Age, formatProvider, cancellationToken)));
        }

        return new UpcomingBirthdaysResponse(upcomingBirthdays, staticTexts);
    }

    protected override IReadOnlyDictionary<StaticTextKey, IEnumerable<object>> GetStaticTextSpecifications(UpcomingBirthdaysRequest request, IReadOnlyCollection<ContactModel> contacts)
    {
        IReadOnlyDictionary<StaticTextKey, IEnumerable<object>> staticTextSpecifications = base.GetStaticTextSpecifications(request, contacts);

        return new Dictionary<StaticTextKey, IEnumerable<object>>(staticTextSpecifications)
        {
            { StaticTextKey.DateOfBirth, StaticTextKey.DateOfBirth.DefaultArguments() },
            { StaticTextKey.Age, StaticTextKey.Age.DefaultArguments() },
            { StaticTextKey.UpcomingBirthday, StaticTextKey.UpcomingBirthday.DefaultArguments() },
            { StaticTextKey.UpcomingBirthdays, StaticTextKey.UpcomingBirthdays.DefaultArguments() }
        };
    }

    private static bool IsValid(ContactModel contact)
    {
        return contact.Birthday is not null && contact.UpcomingBirthday is not null && IsValidAge(contact.Birthday.Age) && IsValidAge(contact.UpcomingBirthday.Age);
    }

    private static bool IsValidAge(int age)
    {
        return age is >= ContactRuleSetSpecifications.AgeMinimumValue and <= ContactRuleSetSpecifications.AgeMaximumValue;
    }

    private async Task<IValueDisplayer> CreateAgeDisplayerAsync(string label, int age, IFormatProvider formatProvider, CancellationToken cancellationToken)
    {
        string ageText = await _staticTextProvider.GetStaticTextAsync(StaticTextKey.AgeAndYears, [age], formatProvider, cancellationToken);
        return new ValueDisplayer<string>(label, ageText, formatProvider, (value, _) => value);
    }

    #endregion
}