using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;

public class ContactRequest : PageRequestBase
{
    #region Constructor

    public ContactRequest(Guid requestId, IFormatProvider formatProvider, ISecurityContext securityContext, string externalIdentifier)
        : base(requestId, formatProvider, securityContext)
    {
        ExternalIdentifier = externalIdentifier ?? throw new ArgumentNullException(nameof(externalIdentifier));
    }

    #endregion

    #region Properties

    public string ExternalIdentifier { get; }

    #endregion
}