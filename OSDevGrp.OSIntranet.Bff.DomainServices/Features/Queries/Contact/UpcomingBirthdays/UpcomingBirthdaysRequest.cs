using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;

public class UpcomingBirthdaysRequest : PageRequestBase
{
    #region Constructor

    public UpcomingBirthdaysRequest(Guid requestId, IFormatProvider formatProvider, ISecurityContext securityContext, int withinDays)
        : base(requestId, formatProvider, securityContext)
    {
        WithinDays = withinDays;
    }

    #endregion

    #region Properties

    public int WithinDays { get; }

    #endregion
}