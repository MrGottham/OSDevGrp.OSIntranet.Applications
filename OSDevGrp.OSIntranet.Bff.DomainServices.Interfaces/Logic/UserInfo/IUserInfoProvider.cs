using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using System.Security.Claims;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.UserInfo;

public interface IUserInfoProvider
{
    bool IsAuthenticated(ClaimsPrincipal claimsPrincipal);

    Task<IUserInfoModel?> GetUserInfoAsync(ISecurityContext securityContext, CancellationToken cancellationToken = default);
}