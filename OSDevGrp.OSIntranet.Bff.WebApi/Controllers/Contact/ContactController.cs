using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contact;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.Contacts;
using OSDevGrp.OSIntranet.Bff.DomainServices.Features.Queries.Contact.UpcomingBirthdays;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Cqs;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.SecurityContext;
using OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact.Dtos;
using OSDevGrp.OSIntranet.Bff.WebApi.ModelBinders;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mime;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Controllers.Contact;

[Authorize(Policy = Policies.Contact)]
[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{
    #region Private variables

    private readonly IFormatProvider _formatProvider;
    private readonly ISecurityContextProvider _securityContextProvider;

    #endregion

    #region Constructor

    public ContactController(IFormatProvider formatProvider, ISecurityContextProvider securityContextProvider)
    {
        _formatProvider = formatProvider;
        _securityContextProvider = securityContextProvider;
    }

    #endregion

    #region Methods

    [HttpGet]
    [HttpGet("contacts")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ContactsResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> ContactsAsync([FromServices] IQueryFeature<ContactsRequest, ContactsResponse> queryFeature, CancellationToken cancellationToken, [FromQuery][ModelBinder(typeof(RawQueryStringModelBinder))][MinLength(ValidationValues.ContactFilterMinLength)][MaxLength(ValidationValues.ContactFilterMaxLength)] string? filter = null)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        ContactsRequest request = new ContactsRequest(Guid.NewGuid(), _formatProvider, securityContext, filter);
        ContactsResponse response = await queryFeature.ExecuteAsync(request, cancellationToken);

        return Ok(ContactsResponseDto.Map(response));
    }

    [HttpGet("withbirthdays")]
    [ProducesResponseType(typeof(UpcomingBirthdaysResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> UpcomingBirthdaysAsync([FromServices] IQueryFeature<UpcomingBirthdaysRequest, UpcomingBirthdaysResponse> queryFeature, [FromQuery][Required][Range(0, 365)] int withinDays, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        UpcomingBirthdaysRequest request = new UpcomingBirthdaysRequest(Guid.NewGuid(), _formatProvider, securityContext, withinDays);
        UpcomingBirthdaysResponse response = await queryFeature.ExecuteAsync(request, cancellationToken);

        return Ok(UpcomingBirthdaysResponseDto.Map(response));
    }

    [HttpGet("{externalIdentifier}")]
    [ProducesResponseType(typeof(ContactResponseDto), (int)HttpStatusCode.OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Unauthorized, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.Forbidden, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.InternalServerError, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> ContactAsync([FromServices] IQueryFeature<ContactRequest, ContactResponse> queryFeature, [FromRoute][Required][MinLength(ValidationValues.ContactExternalIdentifierMinLength)][MaxLength(ValidationValues.ContactExternalIdentifierMaxLength)] string externalIdentifier, CancellationToken cancellationToken)
    {
        ISecurityContext securityContext = await _securityContextProvider.GetCurrentSecurityContextAsync(cancellationToken);

        ContactRequest request = new ContactRequest(Guid.NewGuid(), _formatProvider, securityContext, externalIdentifier);
        ContactResponse response = await queryFeature.ExecuteAsync(request, cancellationToken);

        return Ok(ContactResponseDto.Map(response));
    }

    #endregion
}