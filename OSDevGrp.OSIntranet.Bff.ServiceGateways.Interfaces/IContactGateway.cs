using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;

public interface IContactGateway : IServiceGateway
{
    Task<IEnumerable<ContactModel>> GetContactsAsync(string? filter, CancellationToken cancellationToken = default);

    Task<ContactModel> GetContactAsync(string externalIdentifier, CancellationToken cancellationToken = default);

    Task<IEnumerable<ContactModel>> GetUpcomingBirthdaysAsync(int withinDays, CancellationToken cancellationToken = default);
}