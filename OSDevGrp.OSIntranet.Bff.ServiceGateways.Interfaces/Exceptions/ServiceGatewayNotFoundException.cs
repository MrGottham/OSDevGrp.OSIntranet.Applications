namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;

public class ServiceGatewayNotFoundException : ServiceGatewayExceptionBase
{
    #region Constructors

    public ServiceGatewayNotFoundException(string message) 
        : base(message)
    {
    }

    public ServiceGatewayNotFoundException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }

    #endregion
}