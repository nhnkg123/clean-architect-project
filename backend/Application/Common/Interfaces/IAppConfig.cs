namespace Application.Common.Interfaces;

/// <summary>
/// The interface is used to get the app configurationmary>
/// </summary>
public interface IAppConfig
{
    string GetSetting(string key);
}