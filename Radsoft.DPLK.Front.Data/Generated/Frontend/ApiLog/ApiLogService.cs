namespace Radsoft.DPLK.Front.App.Client.Services;

public class ApiLogService : IApiLogService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ApiLogService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ApiLogResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ApiLogResponse>>(HttpMethod.Get, $"/v1/ApiLog/get/{id}", null));
    }

    public async Task<ListResponse<ApiLogResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ApiLogResponse>>(HttpMethod.Post, $"/v1/ApiLog/list", request));
    }

    public async Task<StatusResponse> Add(ApiLogRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ApiLog/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ApiLogRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ApiLog/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ApiLog/delete/{id}", null));
    }

    
}

