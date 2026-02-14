namespace Radsoft.DPLK.Front.App.Client.Services;

public class ChangeLogService : IChangeLogService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ChangeLogService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ChangeLogResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ChangeLogResponse>>(HttpMethod.Get, $"/v1/ChangeLog/get/{id}", null));
    }

    public async Task<ListResponse<ChangeLogResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ChangeLogResponse>>(HttpMethod.Post, $"/v1/ChangeLog/list", request));
    }

    public async Task<StatusResponse> Add(ChangeLogRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ChangeLog/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ChangeLogRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ChangeLog/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ChangeLog/delete/{id}", null));
    }

    
}

