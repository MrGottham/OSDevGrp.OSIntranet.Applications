using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;

internal class ContactFeature : ExternalContactProviderFeatureBase<ContactRequest, ContactResponse, ContactModel>
{
    #region Private variables

    private readonly IContactGateway _contactGateway;

    #endregion

    #region Constructor

    public ContactFeature(IPermissionChecker permissionChecker, IContactGateway contactGateway, IStaticTextProvider staticTextProvider)
        : base(permissionChecker, staticTextProvider)
    {
        _contactGateway = contactGateway;
    }

    #endregion

    #region Methods

    public override async Task<ContactResponse> ExecuteAsync(ContactRequest request, CancellationToken cancellationToken = default)
    {
        ContactModel contact = await _contactGateway.GetContactAsync(request.ExternalIdentifier, cancellationToken);

        IReadOnlyDictionary<StaticTextKey, string> staticTexts = await GetStaticTextsAsync(request, contact, cancellationToken);

        return new ContactResponse(contact, staticTexts);
    }

    #endregion
}