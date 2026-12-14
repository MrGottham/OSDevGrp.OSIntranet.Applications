using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Net;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Extensions;

public static class WebApiClientExceptionExtensions
{
    #region Private constants

    private const string UnauthorizedText = "You are not authorized to perform the requested operation.";
    private const string NotFoundText = "The requested resource was not found.";
    private const string ForbiddenText = "You are not permitted to perform the requested operation.";
    private const string ServerErrorText = "An external server error has occurred.";

    #endregion

    #region Methods

    public static ServiceGatewayExceptionBase ToServiceGatewayException(this WebApiClientException webApiClientException)
    {
        return webApiClientException.ToServiceGatewayException(webApiClientException.Message, webApiClientException);
    }

    public static ServiceGatewayExceptionBase ToServiceGatewayException(this WebApiClientException<ErrorModel> webApiClientException)
    {
        string message = ExtractErrorMessage(webApiClientException.Result?.ErrorMessage);
        return webApiClientException.ToServiceGatewayException(message, webApiClientException);
    }

    public static ServiceGatewayExceptionBase ToServiceGatewayException(this WebApiClientException<ErrorResponseModel> webApiClientException)
    {
        ErrorResponseModel? errorResponseModel = webApiClientException.Result;
        string message = BuildErrorResponseMessage(errorResponseModel);
        return webApiClientException.ToServiceGatewayException(message, webApiClientException);
    }

    private static string ExtractErrorMessage(string? errorMessage)
    {
        return string.IsNullOrWhiteSpace(errorMessage) ? "An error occurred from the external service." : errorMessage;
    }

    private static string BuildErrorResponseMessage(ErrorResponseModel? errorResponseModel)
    {
        if (errorResponseModel == null)
        {
            return "An error response was received from the external service.";
        }

        string error = string.IsNullOrWhiteSpace(errorResponseModel.Error) ? "unknown_error" : errorResponseModel.Error;

        if (string.IsNullOrWhiteSpace(errorResponseModel.Error_description))
        {
            return error;
        }

        return $"{error}{Environment.NewLine}{errorResponseModel.Error_description}";
    }

    private static ServiceGatewayExceptionBase ToServiceGatewayException(this WebApiClientException webApiClientException, string message, Exception innerException)
    {
        if (webApiClientException.IsBadRequest())
        {
            return new ServiceGatewayBadRequestException(message, innerException);
        }

        if (webApiClientException.IsUnauthorized())
        {
            return new ServiceGatewayUnauthorizedException(UnauthorizedText, innerException);
        }

        if (webApiClientException.IsNotFound())
        {
            return new ServiceGatewayNotFoundException(NotFoundText, innerException);
        }

        if (webApiClientException.IsForbidden())
        {
            return new ServiceGatewayForbiddenException(ForbiddenText, innerException);
        }

        if (webApiClientException.IsServerError())
        {
            return new ServiceGatewayServerErrorException(ServerErrorText, innerException);
        }

        throw new NotSupportedException($"Unsupported status code: {webApiClientException.StatusCode}", webApiClientException);
    }

    private static bool IsBadRequest(this WebApiClientException webApiClientException)
    {
        return (HttpStatusCode) webApiClientException.StatusCode == HttpStatusCode.BadRequest;
    }

    private static bool IsUnauthorized(this WebApiClientException webApiClientException)
    {
        return (HttpStatusCode) webApiClientException.StatusCode == HttpStatusCode.Unauthorized;
    }

    private static bool IsNotFound(this WebApiClientException webApiClientException)
    {
        return (HttpStatusCode) webApiClientException.StatusCode == HttpStatusCode.NotFound;
    }

    private static bool IsForbidden(this WebApiClientException webApiClientException)
    {
        return (HttpStatusCode) webApiClientException.StatusCode == HttpStatusCode.Forbidden;
    }

    private static bool IsServerError(this WebApiClientException webApiClientException)
    {
        return webApiClientException.StatusCode >= 500 && webApiClientException.StatusCode < 600;
    }

    #endregion
}