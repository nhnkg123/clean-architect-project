using Application.Common.Exceptions;
using Application.Common.Interfaces;

namespace WebAPI.Services;

public class AppConfig : IAppConfig
{
    private readonly IConfiguration _configuration;
    public AppConfig(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GetSetting(string key)
    {
        return _configuration[key] ?? throw new AppConfigNotFoundException(key);
    }
}
