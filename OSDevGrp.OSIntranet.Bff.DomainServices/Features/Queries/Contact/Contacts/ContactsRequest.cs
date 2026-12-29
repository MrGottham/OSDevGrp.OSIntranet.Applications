using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;

public class ContactsRequest : PageRequestBase
{
    #region Constructor

    public ContactsRequest(Guid requestId, IFormatProvider formatProvider, ISecurityContext securityContext, string? filter)
        : base(requestId, formatProvider, securityContext)
    {
        Filter = filter;
    }

    #endregion

    #region Properties

    public string? Filter { get; }

    #endregion
}