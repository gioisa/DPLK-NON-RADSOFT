namespace Radsoft.DPLK.Front.App.Client.Services;

public class ConfigService : IConfigService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ConfigService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ConfigResponse>> Get(string id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ConfigResponse>>(HttpMethod.Get, $"/v1/Config/get/{id}", null));
    }

    public async Task<ListResponse<ConfigResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ConfigResponse>>(HttpMethod.Post, $"/v1/Config/list", request));
    }

    public async Task<StatusResponse> Add(ConfigRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Config/add", request));
    }

    public async Task<StatusResponse> Edit(string id, ConfigRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/Config/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (string id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Config/delete/{id}", null));
    }

    
}

