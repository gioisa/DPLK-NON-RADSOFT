namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IBaseLocalService
{
    Task<string> GetBaseApiUrl();
}

public class BaseLocalService : IBaseLocalService
{
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly NavigationManager _NavManager;

    public BaseLocalService(IHttpRequestHelper httpRequestHelper, NavigationManager navManager)
    {
        _HttpRequestHelper = httpRequestHelper;
        _NavManager = navManager;

    }

    public async Task<string> GetBaseApiUrl()
    {
        var res = await _HttpRequestHelper.DoRequest<string>(HttpMethod.Get, null, $"{_NavManager.BaseUri}UrlApi", null);
        return res.Result;
    }
}
