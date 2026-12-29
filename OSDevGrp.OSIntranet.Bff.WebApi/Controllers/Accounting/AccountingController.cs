using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Commands.Accounting;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.Accounting;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.AccountingPreCreation;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.Accountings;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.AccountingSummary;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.AccountSummary;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.BudgetAccountSummary;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.ContactAccountSummary;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Accounting.PostingJournal;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Notifications;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Logic.Validation;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Accounting.Dtos;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mime;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Accounting;

[Authorize(Policy = Policies.Accounting)]
[ApiController]
[Route("api/accounting")]
public class AccountingController : ControllerBase
{
    #region Private variables

    private readonly TimeProvider _timeProvider;
    private readonly IFormatProvider _formatProvider;
    private readonly ISecurityContextProvider _securityContextProvider;

    #endregion

    #region Constructor

    public AccountingController(TimeProvider timeProvider, IFormatProvider formatProvider, ISecurityContextProvider securityContextProvider)
    {
        _timeProvider = timeProvider;
        _formatProvider = formatProvider;
        _securityContextProvider = securityContextProvider;
    }

    #endregion

    #region Methods

    [HttpGet()]
    [HttpGet("acccountings")]
    [ProducesResponseType(typeof(AccountingsResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> AccountingsAsync([FromServices] IQueryFeature<AccountingsRequest, AccountingsResponse> queryFeature, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        AccountingsRequest accountingsRequest = new AccountingsRequest(Guid.NewGuid(), _formatProvider, securityContext);
        AccountingsResponse accountingsResponse = await queryFeature.ExecuteAsync(accountingsRequest, cancellationToken);

        return Ok(AccountingsResponseDto.Map(accountingsResponse));
    }

    [Authorize(Policy = Policies.AccountingCreator)]
    [HttpGet("create")]
    [ProducesResponseType(typeof(AccountingPreCreationResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> AccountingPreCreationAsync([FromServices] IQueryFeature<AccountingPreCreationRequest, AccountingPreCreationResponse> queryFeature, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        AccountingPreCreationRequest accountingPreCreationRequest = new AccountingPreCreationRequest(Guid.NewGuid(), _formatProvider, securityContext);
        AccountingPreCreationResponse accountingPreCreationResponse = await queryFeature.ExecuteAsync(accountingPreCreationRequest, cancellationToken);

        return Ok(AccountingPreCreationResponseDto.Map(accountingPreCreationResponse));
    }

    [Authorize(Policy = Policies.AccountingViewer)]
    [HttpGet("{accountingNumber:int}")]
    [ProducesResponseType(typeof(AccountingResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> AccountingAsync([FromServices] IQueryFeature<AccountingRequest, AccountingResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, CancellationToken cancellationToken, [FromQuery] DateTimeOffset? statusDate = null, [FromQuery][Range(ValidationValues.NumberOfPostingLinesMinValue, ValidationValues.NumberOfPostingLinesMaxValue)] int numberOfPostingLines = 25)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        AccountingRequest accountingRequest = new AccountingRequest(Guid.NewGuid(), accountingNumber, ResolveStatusDate(statusDate), numberOfPostingLines, _formatProvider, securityContext);
        AccountingResponse accountingResponse = await queryFeature.ExecuteAsync(accountingRequest, cancellationToken);

        return Ok(AccountingResponseDto.Map(accountingResponse));
    }

    [Authorize(Policy = Policies.AccountingViewer)]
    [HttpGet("{accountingNumber:int}/summary")]
    [ProducesResponseType(typeof(AccountingSummaryResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> AccountingSummeryAsync([FromServices] IQueryFeature<AccountingSummaryRequest, AccountingSummaryResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, CancellationToken cancellationToken, [FromQuery] DateTimeOffset? statusDate = null, [FromQuery][Range(ValidationValues.NumberOfPostingLinesMinValue, ValidationValues.NumberOfPostingLinesMaxValue)] int numberOfPostingLines = 5)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        AccountingSummaryRequest accountingSummaryRequest = new AccountingSummaryRequest(Guid.NewGuid(), accountingNumber, ResolveStatusDate(statusDate), numberOfPostingLines, _formatProvider, securityContext);
        AccountingSummaryResponse accountingSummaryResponse = await queryFeature.ExecuteAsync(accountingSummaryRequest, cancellationToken);

        return Ok(AccountingSummaryResponseDto.Map(accountingSummaryResponse));
    }

    [Authorize(Policy = Policies.AccountingViewer)]
    [HttpGet("{accountingNumber:int}/accounts/{accountNumber}/summary")]
    [ProducesResponseType(typeof(AccountSummaryResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> AccountSummeryAsync([FromServices] IQueryFeature<AccountSummaryRequest, AccountSummaryResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, [FromRoute][Required][MinLength(AccountingRuleSetSpecifications.AccountNumberMinLength)][MaxLength(AccountingRuleSetSpecifications.AccountNumberMaxLength)][RegularExpression(AccountingRuleSetSpecifications.AccountNumberRegexPattern)] string accountNumber, CancellationToken cancellationToken, [FromQuery] DateTimeOffset? statusDate = null)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        AccountSummaryRequest accountSummaryRequest = new AccountSummaryRequest(Guid.NewGuid(), accountingNumber, accountNumber, ResolveStatusDate(statusDate), _formatProvider, securityContext);
        AccountSummaryResponse accountSummaryResponse = await queryFeature.ExecuteAsync(accountSummaryRequest, cancellationToken);

        return Ok(AccountSummaryResponseDto.Map(accountSummaryResponse));
    }

    [Authorize(Policy = Policies.AccountingViewer)]
    [HttpGet("{accountingNumber:int}/budgetaccounts/{accountNumber}/summary")]
    [ProducesResponseType(typeof(BudgetAccountSummaryResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> BudgetAccountSummeryAsync([FromServices] IQueryFeature<BudgetAccountSummaryRequest, BudgetAccountSummaryResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, [FromRoute][Required][MinLength(AccountingRuleSetSpecifications.AccountNumberMinLength)][MaxLength(AccountingRuleSetSpecifications.AccountNumberMaxLength)][RegularExpression(AccountingRuleSetSpecifications.AccountNumberRegexPattern)] string accountNumber, CancellationToken cancellationToken, [FromQuery] DateTimeOffset? statusDate = null)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        BudgetAccountSummaryRequest budgetAccountSummaryRequest = new BudgetAccountSummaryRequest(Guid.NewGuid(), accountingNumber, accountNumber, ResolveStatusDate(statusDate), _formatProvider, securityContext);
        BudgetAccountSummaryResponse budgetAccountSummaryResponse = await queryFeature.ExecuteAsync(budgetAccountSummaryRequest, cancellationToken);

        return Ok(BudgetAccountSummaryResponseDto.Map(budgetAccountSummaryResponse));
    }

    [Authorize(Policy = Policies.AccountingViewer)]
    [HttpGet("{accountingNumber:int}/contactaccounts/{accountNumber}/summary")]
    [ProducesResponseType(typeof(ContactAccountSummaryResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> ContactAccountSummeryAsync([FromServices] IQueryFeature<ContactAccountSummaryRequest, ContactAccountSummaryResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, [FromRoute][Required][MinLength(AccountingRuleSetSpecifications.AccountNumberMinLength)][MaxLength(AccountingRuleSetSpecifications.AccountNumberMaxLength)][RegularExpression(AccountingRuleSetSpecifications.AccountNumberRegexPattern)] string accountNumber, CancellationToken cancellationToken, [FromQuery] DateTimeOffset? statusDate = null)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        ContactAccountSummaryRequest contactAccountSummaryRequest = new ContactAccountSummaryRequest(Guid.NewGuid(), accountingNumber, accountNumber, ResolveStatusDate(statusDate), _formatProvider, securityContext);
        ContactAccountSummaryResponse contactAccountSummaryResponse = await queryFeature.ExecuteAsync(contactAccountSummaryRequest, cancellationToken);

        return Ok(ContactAccountSummaryResponseDto.Map(contactAccountSummaryResponse));
    }

    [Authorize(Policy = Policies.AccountingModifier)]
    [HttpGet("{accountingNumber:int}/postingjournal")]
    [ProducesResponseType(typeof(PostingJournalResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> PostingJournalAsync([FromServices] IQueryFeature<PostingJournalRequest, PostingJournalResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        PostingJournalRequest postingJournalRequest = new PostingJournalRequest(Guid.NewGuid(), accountingNumber, ResolveStatusDate(null), _formatProvider, securityContext);
        PostingJournalResponse postingJournalResponse = await queryFeature.ExecuteAsync(postingJournalRequest, cancellationToken);

        return Ok(PostingJournalResponseDto.Map(postingJournalResponse));
    }

    [Authorize(Policy = Policies.AccountingModifier)]
    [HttpPost("{accountingNumber:int}/postingjournal/postinglines")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(typeof(PostingJournalResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> AppendPostingLineToPostingJournalAsync([FromServices] ICommandFeature<AppendPostingLineToPostingJournalRequest> commandFeature, [FromServices] IQueryFeature<PostingJournalRequest, PostingJournalResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, [FromBody][Required] AppendPostingLineToPostingJournalDto dto, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        AppendPostingLineToPostingJournalRequest appendRequest = new AppendPostingLineToPostingJournalRequest(
            Guid.NewGuid(),
            accountingNumber,
            dto.Identifier,
            dto.PostingDate,
            dto.PostingReference,
            dto.Account,
            dto.PostingText,
            dto.BudgetAccount,
            dto.Debit,
            dto.Credit,
            dto.ContactAccount,
            _formatProvider,
            securityContext);

        await commandFeature.ExecuteAsync(appendRequest, cancellationToken);

        PostingJournalRequest postingJournalRequest = new PostingJournalRequest(Guid.NewGuid(), accountingNumber, ResolveStatusDate(null), _formatProvider, securityContext);
        PostingJournalResponse postingJournalResponse = await queryFeature.ExecuteAsync(postingJournalRequest, cancellationToken);

        return Ok(PostingJournalResponseDto.Map(postingJournalResponse));
    }

    [Authorize(Policy = Policies.AccountingModifier)]
    [HttpPost("{accountingNumber:int}/postingjournal/apply")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(typeof(ApplyPostingJournalResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> ApplyPostingJournalAsync([FromServices] ICommandFeature<ApplyPostingJournalRequest> commandFeature, [FromServices] IQueryFeature<NotificationsRequest, NotificationsResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        ApplyPostingJournalRequest applyRequest = new ApplyPostingJournalRequest(Guid.NewGuid(), accountingNumber, _formatProvider, securityContext);

        await commandFeature.ExecuteAsync(applyRequest, cancellationToken);

        NotificationsRequest notificationsRequest = new NotificationsRequest(Guid.NewGuid(), _formatProvider, securityContext);
        NotificationsResponse notificationsResponse = await queryFeature.ExecuteAsync(notificationsRequest, cancellationToken);

        return Ok(ApplyPostingJournalResponseDto.Map(accountingNumber, notificationsResponse));
    }

    [Authorize(Policy = Policies.AccountingModifier)]
    [HttpPut("{accountingNumber:int}/postingjournal/postinglines/{identifier}")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(typeof(PostingJournalResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> ModifyPostingLineInPostingJournalAsync([FromServices] ICommandFeature<ModifyPostingLineInPostingJournalRequest> commandFeature, [FromServices] IQueryFeature<PostingJournalRequest, PostingJournalResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, [FromRoute][Required] Guid identifier, [FromBody][Required] ModifyPostingLineInPostingJournalDto dto, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        ModifyPostingLineInPostingJournalRequest modifyRequest = new ModifyPostingLineInPostingJournalRequest(
            Guid.NewGuid(),
            accountingNumber,
            identifier,
            dto.PostingDate,
            dto.PostingReference,
            dto.Account,
            dto.PostingText,
            dto.BudgetAccount,
            dto.Debit,
            dto.Credit,
            dto.ContactAccount,
            _formatProvider,
            securityContext);

        await commandFeature.ExecuteAsync(modifyRequest, cancellationToken);

        PostingJournalRequest postingJournalRequest = new PostingJournalRequest(Guid.NewGuid(), accountingNumber, ResolveStatusDate(null), _formatProvider, securityContext);
        PostingJournalResponse postingJournalResponse = await queryFeature.ExecuteAsync(postingJournalRequest, cancellationToken);

        return Ok(PostingJournalResponseDto.Map(postingJournalResponse));
    }

    [Authorize(Policy = Policies.AccountingModifier)]
    [HttpDelete("{accountingNumber:int}/postingjournal/postinglines/{identifier}")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(typeof(PostingJournalResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> DeletePostingLineFromPostingJournalAsync([FromServices] ICommandFeature<DeletePostingLineFromPostingJournalRequest> commandFeature, [FromServices] IQueryFeature<PostingJournalRequest, PostingJournalResponse> queryFeature, [FromRoute][Required][Range(AccountingRuleSetSpecifications.AccountingNumberMinValue, AccountingRuleSetSpecifications.AccountingNumberMaxValue)] int accountingNumber, [FromRoute][Required] Guid identifier, [FromHeader(Name = "X-Verification-Key")][Required] string verificationKey, [FromHeader(Name = "X-Verification-Code")][Required] string verificationCode, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        DeletePostingLineFromPostingJournalRequest deleteRequest = new DeletePostingLineFromPostingJournalRequest(
            Guid.NewGuid(),
            accountingNumber,
            identifier,
            verificationKey,
            verificationCode,
            _formatProvider,
            securityContext);

        await commandFeature.ExecuteAsync(deleteRequest, cancellationToken);

        PostingJournalRequest postingJournalRequest = new PostingJournalRequest(Guid.NewGuid(), accountingNumber, ResolveStatusDate(null), _formatProvider, securityContext);
        PostingJournalResponse postingJournalResponse = await queryFeature.ExecuteAsync(postingJournalRequest, cancellationToken);

        return Ok(PostingJournalResponseDto.Map(postingJournalResponse));
    }

    private DateTimeOffset ResolveStatusDate(DateTimeOffset? value)
    {
        return new DateTimeOffset((value ?? _timeProvider.GetLocalNow()).Date);
    }

    #endregion
}