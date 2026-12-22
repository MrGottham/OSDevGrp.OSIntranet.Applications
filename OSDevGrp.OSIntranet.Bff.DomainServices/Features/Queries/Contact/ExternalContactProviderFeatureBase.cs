using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using OSDevGrp.OSIntranet.Bff.DomainServices.Logic.StaticText;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using System.Security.Claims;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact;

internal abstract class ExternalContactProviderFeatureBase<TContactRequest, TContactResponse, TStaticTextArgument> : PageFeatureBase<TContactRequest, TContactResponse, TStaticTextArgument>, IPermissionVerifiable<TContactRequest> where TContactRequest : PageRequestBase where TContactResponse : PageResponseBase
{
    #region Private variables

    private readonly IPermissionChecker _permissionChecker;

    #endregion

    #region Constructor

    protected ExternalContactProviderFeatureBase(IPermissionChecker permissionChecker, IStaticTextProvider staticTextProvider)
        : base(staticTextProvider)
    {
        _permissionChecker = permissionChecker;
    }

    #endregion

    #region Methods

    public Task<bool> VerifyPermissionAsync(ISecurityContext securityContext, TContactRequest request, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
            {
                ClaimsPrincipal user = securityContext.User;
                return _permissionChecker.IsAuthenticated(user) && _permissionChecker.HasContactsAccess(user) && _permissionChecker.HasUsableMicrosoftToken(securityContext.AccessToken.Token);
            }, cancellationToken);
    }

    protected override IReadOnlyDictionary<StaticTextKey, IEnumerable<object>> GetStaticTextSpecifications(TContactRequest request, TStaticTextArgument argument)
    {
        return new Dictionary<StaticTextKey, IEnumerable<object>>
        {
            { StaticTextKey.Contacts, StaticTextKey.Contacts.DefaultArguments() },
            { StaticTextKey.DisplayName, StaticTextKey.DisplayName.DefaultArguments() },
            { StaticTextKey.GivenName, StaticTextKey.GivenName.DefaultArguments() },
            { StaticTextKey.MiddleName, StaticTextKey.MiddleName.DefaultArguments() },
            { StaticTextKey.Surname, StaticTextKey.Surname.DefaultArguments() },
            { StaticTextKey.FullName, StaticTextKey.FullName.DefaultArguments() },
            { StaticTextKey.PrimaryPhone, StaticTextKey.PrimaryPhone.DefaultArguments() },
            { StaticTextKey.SecondaryPhone, StaticTextKey.SecondaryPhone.DefaultArguments() },
            { StaticTextKey.HomePhone, StaticTextKey.HomePhone.DefaultArguments() },
            { StaticTextKey.MobilePhone, StaticTextKey.MobilePhone.DefaultArguments() },
            { StaticTextKey.MailAddress, StaticTextKey.MailAddress.DefaultArguments() }
        };
    }

    #endregion
}