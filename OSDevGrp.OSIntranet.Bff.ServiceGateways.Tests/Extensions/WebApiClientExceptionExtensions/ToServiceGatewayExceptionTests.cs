using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Extensions;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Collections.Generic;
using System.Net;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.Extensions.WebApiClientExceptionExtensions;

[TestFixture]
[Category("UnitTest")]
public class ToServiceGatewayExceptionTests : ServiceGatewayTestBase
{
    #region Private constants

    private const string UnauthorizedText = "You are not authorized to perform the requested operation.";
    private const string NotFoundText = "The requested resource was not found.";
    private const string ForbiddenText = "You are not permitted to perform the requested operation.";
    private const string ServerErrorText = "An external server error has occurred.";

    #endregion

    #region Prviate variables

    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereMessageIsEqualToMessageFromWebApiClientException()
    {
        string message = _fixture.Create<string>();
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, message: message);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(message));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereInnerExceptionIsNotNull()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayUnauthorizedException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereMessageIsEqualToSpecificUnauthorizedText()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(UnauthorizedText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereInnerExceptionIsNotNull()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorException(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayServerErrorException>());
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereMessageIsEqualToSpecificServerErrorText(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(ServerErrorText));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereInnerExceptionIsNotNull(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereInnerExceptionIsEqualToWebApiClientException(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.NotFound);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayNotFoundException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundExceptionWhereMessageIsEqualToSpecificNotFoundText()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.NotFound, message: _fixture.Create<string>());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(NotFoundText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.NotFound);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithProblemDetailsWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundException()
    {
        WebApiClientException<ProblemDetails> webApiClientException = _fixture!.CreateWebApiClientException((int) HttpStatusCode.NotFound, result: _fixture.Create<ProblemDetails>());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayNotFoundException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayForbiddenException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereMessageIsEqualToSpecificForbiddenText()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden, message: _fixture.Create<string>());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Is.EqualTo(ForbiddenText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeIsNotSupported_ThrowsNotSupportedException(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWithSpecificMessage(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.Message, Is.EqualTo($"Unsupported status code: {(int) statusCode}"));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWhereInnerExceptionIsNotNull(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithNonGenericWebApiClientExceptionWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWhereInnerExceptionIsEqualToWebApiClientException(HttpStatusCode statusCode)
    {
        WebApiClientException webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode);

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestException()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereMessageIsEqualToErrorMessageFromErrorModel()
    {
        string errorMessage = _fixture.Create<string>();
        ErrorModel errorModel = _fixture!.CreateErrorModel(errorMessage: errorMessage);
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Is.EqualTo(errorMessage));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereInnerExceptionIsNotNull()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEquaToUnauthorized_ReturnsServiceGatewayUnauthorizedException()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayUnauthorizedException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEquaToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereMessageIsEqualToSpecificUnauthorizedText()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(UnauthorizedText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEquaToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereInnerExceptionIsNotNull()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEquaToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayServerErrorException>());
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereMessageIsEqualToSpecificServerErrorText(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(ServerErrorText));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereInnerExceptionIsNotNull(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereInnerExceptionIsEqualToWebApiClientException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundException()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.NotFound, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayNotFoundException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundExceptionWhereMessageIsEqualToSpecificNotFoundText()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.NotFound, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(NotFoundText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenException()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayForbiddenException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereMessageIsEqualToSpecificForbiddenTextAndNotFromErrorModel()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden, result: _fixture!.CreateErrorModel(errorMessage: _fixture.Create<string>()));

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Is.EqualTo(ForbiddenText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden, result: _fixture!.CreateErrorModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWithSpecificMessage(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.Message, Is.EqualTo($"Unsupported status code: {(int) statusCode}"));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWhereInnerExceptionIsNotNull(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWhereInnerExceptionIsEqualToWebApiClientException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestException()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereMessageIsEqualToCombinationOfErrorAndErrorDescriptionFromErrorResponseModel()
    {
        string error = _fixture.Create<string>();
        string errorDescription = _fixture.Create<string>();
        ErrorResponseModel errorResponseModel = _fixture!.CreateErrorResponseModel(error: error, errorDescription: errorDescription);
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorResponseModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Is.EqualTo($"{error}{Environment.NewLine}{errorDescription}"));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereInnerExceptionIsNotNull()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedException()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayUnauthorizedException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereMessageIsEqualToSpecificUnauthorizedText()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(UnauthorizedText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereInnerExceptionIsNotNull()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayServerErrorException>());
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereMessageIsEqualToSpecificServerErrorText(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(ServerErrorText));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereInnerExceptionIsNotNull(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.NotImplemented)]
    [TestCase(HttpStatusCode.BadGateway)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    [TestCase(HttpStatusCode.GatewayTimeout)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualOrGreatherThanEqualOrGreaterThan500_ReturnsServiceGatewayServerErrorExceptionWhereInnerExceptionIsEqualToWebApiClientException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundException()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.NotFound, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayNotFoundException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundExceptionWhereMessageIsEqualToSpecificNotFoundText()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.NotFound, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Does.StartWith(NotFoundText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenException()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayForbiddenException>());
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereMessageIsEqualToSpecificForbiddenTextAndNotFromErrorResponseModel()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.Message, Is.EqualTo(ForbiddenText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Forbidden, result: _fixture!.CreateErrorResponseModel());

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWithSpecificMessage(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.Message, Is.EqualTo($"Unsupported status code: {(int) statusCode}"));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWhereInnerExceptionIsNotNull(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.InnerException, Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.PaymentRequired)]
    [TestCase(HttpStatusCode.MethodNotAllowed)]
    [TestCase(HttpStatusCode.NotAcceptable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereStatusCodeIsNotSupported_ThrowsNotSupportedExceptionWhereInnerExceptionIsEqualToWebApiClientException(HttpStatusCode statusCode)
    {
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: _fixture!.CreateErrorResponseModel());

        NotSupportedException? result = Assert.Throws<NotSupportedException>(() => webApiClientException.ToServiceGatewayException());

        Assert.That(result!.InnerException, Is.EqualTo(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereErrorMessageIsNullAndStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWithFallbackMessage()
    {
        ErrorModel errorModel = _fixture!.CreateErrorModel(errorMessage: null);
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
        Assert.That(result.Message, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereErrorMessageIsEmptyAndStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWithFallbackMessage()
    {
        ErrorModel errorModel = _fixture!.CreateErrorModel(errorMessage: string.Empty);
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
        Assert.That(result.Message, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereErrorMessageIsNullAndStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWithUnauthorizedText()
    {
        ErrorModel errorModel = _fixture!.CreateErrorModel(errorMessage: null);
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: errorModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayUnauthorizedException>());
        Assert.That(result.Message, Does.StartWith(UnauthorizedText));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorModelWhereErrorMessageIsNullAndStatusCodeEqualTo5xx_ReturnsServiceGatewayServerErrorExceptionWithServerErrorText(HttpStatusCode statusCode)
    {
        ErrorModel errorModel = _fixture!.CreateErrorModel(errorMessage: null);
        WebApiClientException<ErrorModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: errorModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayServerErrorException>());
        Assert.That(result.Message, Does.StartWith(ServerErrorText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereErrorIsNullAndStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWithFallbackMessage()
    {
        ErrorResponseModel errorResponseModel = _fixture!.CreateErrorResponseModel(error: null);
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorResponseModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
        Assert.That(result.Message, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereErrorIsEmptyAndStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWithFallbackMessage()
    {
        ErrorResponseModel errorResponseModel = _fixture!.CreateErrorResponseModel(error: string.Empty);
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorResponseModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
        Assert.That(result.Message, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereErrorDescriptionIsNullAndStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWithErrorOnly()
    {
        string error = _fixture.Create<string>();
        ErrorResponseModel errorResponseModel = _fixture!.CreateErrorResponseModel(error: error, errorDescription: null);
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorResponseModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
        Assert.That(result.Message, Is.EqualTo(error));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereErrorAndErrorDescriptionAreNullAndStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWithFallbackMessage()
    {
        ErrorResponseModel errorResponseModel = _fixture!.CreateErrorResponseModel(error: null, errorDescription: null);
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.BadRequest, result: errorResponseModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
        Assert.That(result.Message, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereErrorIsNullAndStatusCodeEqualToUnauthorized_ReturnsServiceGatewayUnauthorizedExceptionWithUnauthorizedText()
    {
        ErrorResponseModel errorResponseModel = _fixture!.CreateErrorResponseModel(error: null);
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) HttpStatusCode.Unauthorized, result: errorResponseModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayUnauthorizedException>());
        Assert.That(result.Message, Does.StartWith(UnauthorizedText));
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(HttpStatusCode.InternalServerError)]
    [TestCase(HttpStatusCode.ServiceUnavailable)]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithErrorResponseModelWhereErrorIsNullAndStatusCodeEqualTo5xx_ReturnsServiceGatewayServerErrorExceptionWithServerErrorText(HttpStatusCode statusCode)
    {
        ErrorResponseModel errorResponseModel = _fixture!.CreateErrorResponseModel(error: null);
        WebApiClientException<ErrorResponseModel> webApiClientException = _fixture!.CreateWebApiClientException(statusCode: (int) statusCode, result: errorResponseModel);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayServerErrorException>());
        Assert.That(result.Message, Does.StartWith(ServerErrorText));
    }

    #region ProblemDetails

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithProblemDetailsWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereMessageIsEqualToSpecificForbiddenText()
    {
        WebApiClientException<ProblemDetails> webApiClientException = CreateProblemDetailsWebApiClientException(HttpStatusCode.Forbidden);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayForbiddenException>());
        Assert.That(result.Message, Is.EqualTo(ForbiddenText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithProblemDetailsWhereStatusCodeEqualToForbidden_ReturnsServiceGatewayForbiddenExceptionWhereInnerExceptionIsEqualToWebApiClientException()
    {
        WebApiClientException<ProblemDetails> webApiClientException = CreateProblemDetailsWebApiClientException(HttpStatusCode.Forbidden);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result.InnerException, Is.SameAs(webApiClientException));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithProblemDetailsWhereStatusCodeEqualToNotFound_ReturnsServiceGatewayNotFoundExceptionWhereMessageIsEqualToSpecificNotFoundText()
    {
        WebApiClientException<ProblemDetails> webApiClientException = CreateProblemDetailsWebApiClientException(HttpStatusCode.NotFound);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayNotFoundException>());
        Assert.That(result.Message, Is.EqualTo(NotFoundText));
    }

    [Test]
    [Category("UnitTest")]
    public void ToServiceGatewayException_WithGenericWebApiClientExceptionWithProblemDetailsWhereStatusCodeEqualToBadRequest_ReturnsServiceGatewayBadRequestExceptionWhereMessageStartsWithWebApiClientExceptionMessage()
    {
        string message = _fixture!.Create<string>();
        WebApiClientException<ProblemDetails> webApiClientException = CreateProblemDetailsWebApiClientException(HttpStatusCode.BadRequest, message);

        ServiceGatewayExceptionBase result = webApiClientException.ToServiceGatewayException();

        Assert.That(result, Is.TypeOf<ServiceGatewayBadRequestException>());
        Assert.That(result.Message, Does.StartWith(message));
    }

    private WebApiClientException<ProblemDetails> CreateProblemDetailsWebApiClientException(HttpStatusCode statusCode, string? message = null)
    {
        return new WebApiClientException<ProblemDetails>(
            message ?? _fixture!.Create<string>(),
            (int) statusCode,
            _fixture!.Create<string>(),
            new Dictionary<string, IEnumerable<string>>(),
            _fixture!.Create<ProblemDetails>(),
            null);
    }

    #endregion
}