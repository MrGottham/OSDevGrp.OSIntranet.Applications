namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;

public class ServiceGatewayForbiddenException : ServiceGatewayExceptionBase
{
    #region Constructors

    public ServiceGatewayForbiddenException(string message) 
        : base(message)
    {
    }

    public ServiceGatewayForbiddenException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }

    #endregion
}