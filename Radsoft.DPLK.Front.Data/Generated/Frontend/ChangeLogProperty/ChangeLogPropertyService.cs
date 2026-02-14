namespace Radsoft.DPLK.Front.App.Client.Services;

public class ChangeLogPropertyService : IChangeLogPropertyService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ChangeLogPropertyService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ChangeLogPropertyResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ChangeLogPropertyResponse>>(HttpMethod.Get, $"/v1/ChangeLogProperty/get/{id}", null));
    }

    public async Task<ListResponse<ChangeLogPropertyResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ChangeLogPropertyResponse>>(HttpMethod.Post, $"/v1/ChangeLogProperty/list", request));
    }

    public async Task<StatusResponse> Add(ChangeLogPropertyRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ChangeLogProperty/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ChangeLogPropertyRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ChangeLogProperty/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ChangeLogProperty/delete/{id}", null));
    }

    
}

