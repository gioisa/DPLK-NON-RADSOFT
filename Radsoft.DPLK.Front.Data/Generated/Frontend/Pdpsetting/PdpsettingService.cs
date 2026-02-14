namespace Radsoft.DPLK.Front.App.Client.Services;

public class PdpsettingService : IPdpsettingService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public PdpsettingService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<PdpsettingResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PdpsettingResponse>>(HttpMethod.Get, $"/v1/Pdpsetting/get/{id}", null));
    }

    public async Task<ListResponse<PdpsettingResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PdpsettingResponse>>(HttpMethod.Post, $"/v1/Pdpsetting/list", request));
    }

    public async Task<StatusResponse> Add(PdpsettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Pdpsetting/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, PdpsettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/Pdpsetting/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Pdpsetting/delete/{id}", null));
    }

    
}

