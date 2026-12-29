using OSDevGrp.OSIntranet.Bff.ServiceGateways.Extensions;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.WebApi.ClientApi;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways;

internal class AccountingGateway : ServiceGatewayBase, IAccountingGateway
{
    #region Constructor

    public AccountingGateway(IWebApiClient webApiClient)
        : base(webApiClient)
    {
    }

    #endregion

    #region Methods

    public async Task<IEnumerable<AccountingModel>> GetAccountingsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.AccountingsAsync(ApiVersions.Version1_0, cancellationToken);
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

    public async Task<AccountingModel> GetAccountingAsync(int accountingNumber, DateTimeOffset statusDate, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.AccountingAsync(accountingNumber, statusDate, ApiVersions.Version1_0, cancellationToken);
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

    public async Task<AccountModel> GetAccountAsync(int accountingNumber, string accountNumber, DateTimeOffset statusDate, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.AccountsAsync(accountingNumber, accountNumber, statusDate, ApiVersions.Version1_0, cancellationToken);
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

    public async Task<BudgetAccountModel> GetBudgetAccountAsync(int accountingNumber, string accountNumber, DateTimeOffset statusDate, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.BudgetaccountsAsync(accountingNumber, accountNumber, statusDate, ApiVersions.Version1_0, cancellationToken);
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

    public async Task<ContactAccountModel> GetContactAccountAsync(int accountingNumber, string accountNumber, DateTimeOffset statusDate, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.ContactaccountsAsync(accountingNumber, accountNumber, statusDate, ApiVersions.Version1_0, cancellationToken);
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

    public async Task<ApplyPostingJournalModel> GetPostingJournalAsync(int accountingNumber, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.PostingjournalGETAsync(accountingNumber, ApiVersions.Version1_0, cancellationToken);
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

    public async Task<ApplyPostingJournalModel> SavePostingJournalAsync(int accountingNumber, ApplyPostingJournalModel postingJournal, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.PostingjournalPOSTAsync(accountingNumber, ApiVersions.Version1_0, postingJournal, cancellationToken);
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

    public async Task<ApplyPostingJournalResultModel> ApplyPostingJournalAsync(int accountingNumber, ApplyPostingJournalModel postingJournal, CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.PostinglinesAsync(accountingNumber, ApiVersions.Version1_0, postingJournal.ApplyPostingLines, cancellationToken);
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

    public async Task<IEnumerable<PostingLineModel>> GetPostingLinesAsync(int accountingNumber, DateTimeOffset statusDate, int numberOfPostingLines, Predicate<PostingLineModel> filter, CancellationToken cancellationToken = default)
    {
        try
        {
            IEnumerable<PostingLineModel> postingLines = await WebApiClient.PostinglinesAllAsync(accountingNumber, statusDate, numberOfPostingLines, ApiVersions.Version1_0, cancellationToken);

            return postingLines
                .Where(postingLine => filter(postingLine))
                .ToArray();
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

    public async Task<IEnumerable<AccountGroupModel>> GetAccountGroupsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.AccountgroupsAsync(ApiVersions.Version1_0, cancellationToken);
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

    public async Task<IEnumerable<BudgetAccountGroupModel>> GetBudgetAccountGroupsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.BudgetaccountgroupsAsync(ApiVersions.Version1_0, cancellationToken);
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

    public async Task<IEnumerable<PaymentTermModel>> GetPaymentTermsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.PaymenttermsAsync(ApiVersions.Version1_0, cancellationToken);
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

    public async Task<IEnumerable<LetterHeadModel>> GetLetterHeadsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await WebApiClient.LetterheadsAsync(ApiVersions.Version1_0, cancellationToken);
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