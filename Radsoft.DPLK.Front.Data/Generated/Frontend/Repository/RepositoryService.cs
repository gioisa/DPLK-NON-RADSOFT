namespace Radsoft.DPLK.Front.App.Client.Services;

public class RepositoryService : IRepositoryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public RepositoryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<RepositoryResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<RepositoryResponse>>(HttpMethod.Get, $"/v1/Repository/get/{id}", null));
    }

    public async Task<ListResponse<RepositoryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<RepositoryResponse>>(HttpMethod.Post, $"/v1/Repository/list", request));
    }

    public async Task<StatusResponse> Add(RepositoryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Repository/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, RepositoryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/Repository/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Repository/delete/{id}", null));
    }

    
}

