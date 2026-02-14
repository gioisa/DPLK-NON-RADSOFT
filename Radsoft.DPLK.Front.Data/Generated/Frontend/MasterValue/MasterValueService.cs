namespace Radsoft.DPLK.Front.App.Client.Services;

public class MasterValueService : IMasterValueService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MasterValueService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<MasterValueResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<MasterValueResponse>>(HttpMethod.Get, $"/v1/MasterValue/get/{id}", null));
    }

    public async Task<ListResponse<MasterValueResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MasterValueResponse>>(HttpMethod.Post, $"/v1/MasterValue/list", request));
    }

    public async Task<StatusResponse> Add(MasterValueRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MasterValue/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MasterValueRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MasterValue/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MasterValue/delete/{id}", null));
    }

    
}

