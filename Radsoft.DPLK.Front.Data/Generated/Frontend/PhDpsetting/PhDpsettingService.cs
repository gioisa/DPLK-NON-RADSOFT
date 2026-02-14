namespace Radsoft.DPLK.Front.App.Client.Services;

public class PhDpsettingService : IPhDpsettingService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public PhDpsettingService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<PhDpsettingResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PhDpsettingResponse>>(HttpMethod.Get, $"/v1/PhDpsetting/get/{id}", null));
    }

    public async Task<ListResponse<PhDpsettingResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PhDpsettingResponse>>(HttpMethod.Post, $"/v1/PhDpsetting/list", request));
    }

    public async Task<StatusResponse> Add(PhDpsettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/PhDpsetting/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, PhDpsettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/PhDpsetting/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/PhDpsetting/delete/{id}", null));
    }

    
}

