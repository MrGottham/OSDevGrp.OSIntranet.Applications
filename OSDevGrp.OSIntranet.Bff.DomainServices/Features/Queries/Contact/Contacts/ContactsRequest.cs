using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;

public class ContactsRequest : PageRequestBase
{
    #region Constructor

    public ContactsRequest(Guid requestId, IFormatProvider formatProvider, ISecurityContext securityContext)
        : base(requestId, formatProvider, securityContext)
    {
    }

    #endregion
}