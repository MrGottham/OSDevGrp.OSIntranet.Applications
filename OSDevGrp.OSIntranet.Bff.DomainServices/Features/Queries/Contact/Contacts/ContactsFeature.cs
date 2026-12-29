using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;

internal class ContactsFeature : ExternalContactProviderFeatureBase<ContactsRequest, ContactsResponse, IReadOnlyCollection<ContactModel>>
{
    #region Private variables

    private readonly IContactGateway _contactGateway;

    #endregion

    #region Constructor

    public ContactsFeature(IPermissionChecker permissionChecker, IContactGateway contactGateway, IStaticTextProvider staticTextProvider)
        : base(permissionChecker, staticTextProvider)
    {
        _contactGateway = contactGateway;
    }

    #endregion

    #region Methods

    public override async Task<ContactsResponse> ExecuteAsync(ContactsRequest request, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<ContactModel> contacts = (await _contactGateway.GetContactsAsync(request.Filter, cancellationToken)).ToArray();

        IReadOnlyDictionary<StaticTextKey, string> staticTexts = await GetStaticTextsAsync(request, contacts, cancellationToken);

        return new ContactsResponse(contacts, staticTexts);
    }

    protected override IReadOnlyDictionary<StaticTextKey, IEnumerable<object>> GetStaticTextSpecifications(ContactsRequest request, IReadOnlyCollection<ContactModel> argument)
    {
        IDictionary<StaticTextKey, IEnumerable<object>> staticTextSpecifications = new Dictionary<StaticTextKey, IEnumerable<object>>(base.GetStaticTextSpecifications(request, argument));
        staticTextSpecifications.Add(StaticTextKey.CreateNewContact, StaticTextKey.CreateNewContact.DefaultArguments());
        staticTextSpecifications.Add(StaticTextKey.Filter, StaticTextKey.Filter.DefaultArguments());

        return staticTextSpecifications.AsReadOnly();
    }

    #endregion
}