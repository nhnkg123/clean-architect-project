using Application.Common.Interfaces;

namespace Application.Common.Exceptions;

public class AppConfigNotFoundException : Exception, IBusinessError
{
    public AppConfigNotFoundException() : base()
    {
    }

    public AppConfigNotFoundException(string message) : base(message)
    {
    }

    public string Code => Constants.Exceptions.APP_CONFIG_NOT_FOUND_CODE;

    public int Status => 500;

    public bool Success => false;
}