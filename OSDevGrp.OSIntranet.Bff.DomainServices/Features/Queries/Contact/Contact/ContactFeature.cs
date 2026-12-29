using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.DynamicText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;

internal class ContactFeature : ExternalContactProviderFeatureBase<ContactRequest, ContactResponse, ContactModel>
{
    #region Private variables

    private readonly IContactGateway _contactGateway;
    private readonly IContactTextsBuilder _contactTextsBuilder;

    #endregion

    #region Constructor

    public ContactFeature(IPermissionChecker permissionChecker, IContactGateway contactGateway, IStaticTextProvider staticTextProvider, IContactTextsBuilder contactTextsBuilder)
        : base(permissionChecker, staticTextProvider)
    {
        _contactGateway = contactGateway;
        _contactTextsBuilder = contactTextsBuilder;
    }

    #endregion

    #region Methods

    public override async Task<ContactResponse> ExecuteAsync(ContactRequest request, CancellationToken cancellationToken = default)
    {
        ContactModel contact = await _contactGateway.GetContactAsync(request.ExternalIdentifier, cancellationToken);

        IReadOnlyDictionary<StaticTextKey, string> staticTexts = await GetStaticTextsAsync(request, contact, cancellationToken);
        IContactTexts dynamicTexts = await _contactTextsBuilder.BuildAsync(contact, request.FormatProvider, cancellationToken);

        return new ContactResponse(contact, dynamicTexts, staticTexts);
    }

    protected override IReadOnlyDictionary<StaticTextKey, IEnumerable<object>> GetStaticTextSpecifications(ContactRequest request, ContactModel contact)
    {
        IReadOnlyDictionary<StaticTextKey, IEnumerable<object>> staticTextSpecifications = base.GetStaticTextSpecifications(request, contact);

        return new Dictionary<StaticTextKey, IEnumerable<object>>(staticTextSpecifications)
        {
            { StaticTextKey.DateOfBirth, StaticTextKey.DateOfBirth.DefaultArguments() },
            { StaticTextKey.Age, StaticTextKey.Age.DefaultArguments() },
            { StaticTextKey.UpcomingBirthday, StaticTextKey.UpcomingBirthday.DefaultArguments() }
        };
    }

    #endregion
}