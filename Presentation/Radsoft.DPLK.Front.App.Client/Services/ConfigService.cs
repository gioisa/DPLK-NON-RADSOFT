namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IConfigService
{
    Task<ObjectResponse<EmailConfig>> GetConfigEmail();
    Task<ObjectResponse<SettingConfig>> GetConfigSetting();
    Task<StatusResponse> SaveConfigEmail(EmailConfig request);
    Task<StatusResponse> SaveConfigSetting(SettingConfig request);
}

public class ConfigService : IConfigService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ConfigService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<EmailConfig>> GetConfigEmail()
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<EmailConfig>>(HttpMethod.Get, "/v1/Config/get_email", null));
    }

    public async Task<ObjectResponse<SettingConfig>> GetConfigSetting()
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<SettingConfig>>(HttpMethod.Get, "/v1/Config/get_setting", null));
    }

    public async Task<StatusResponse> SaveConfigEmail(EmailConfig request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, "/v1/Config/save_email", request));
    }

    public async Task<StatusResponse> SaveConfigSetting(SettingConfig request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, "/v1/Config/save_setting", request));
    }
}
