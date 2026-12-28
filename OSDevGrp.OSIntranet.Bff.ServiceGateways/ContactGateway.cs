using OSDevGrp.OSIntranet.Bff.ServiceGateways.Extensions;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways;

internal class ContactGateway : ServiceGatewayBase, IContactGateway
{
    #region Constructor

    public ContactGateway(IWebApiClient webApiClient)
        : base(webApiClient)
    {
    }

    #endregion

    #region Methods

    public async Task<IEnumerable<ContactModel>> GetContactsAsync(string? filter, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.ContactsAsync(filter, ApiVersions.Version1_0, cancellationToken);
        }
        catch (WebApiClientException<ErrorModel> ex)
        {
            throw ex.ToServiceGatewayException();
        }
        catch (WebApiClientException ex)
        {
            throw ex.ToServiceGatewayException();
        }
    }

    public async Task<ContactModel> GetContactAsync(string externalIdentifier, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.ContactAsync(externalIdentifier, ApiVersions.Version1_0, cancellationToken);
        }
        catch (WebApiClientException<ErrorModel> ex)
        {
            throw ex.ToServiceGatewayException();
        }
        catch (WebApiClientException ex)
        {
            throw ex.ToServiceGatewayException();
        }
    }

    public async Task<IEnumerable<ContactModel>> GetUpcomingBirthdaysAsync(int withinDays, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.WithbirthdaysAsync(withinDays, ApiVersions.Version1_0, cancellationToken);
        }
        catch (WebApiClientException<ErrorModel> ex)
        {
            throw ex.ToServiceGatewayException();
        }
        catch (WebApiClientException ex)
        {
            throw ex.ToServiceGatewayException();
        }
    }

    #endregion
}