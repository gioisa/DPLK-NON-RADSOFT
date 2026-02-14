namespace Radsoft.DPLK.Front.App.Client.Services;

public class PdpsettingDetailService : IPdpsettingDetailService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public PdpsettingDetailService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<PdpsettingDetailResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PdpsettingDetailResponse>>(HttpMethod.Get, $"/v1/PdpsettingDetail/get/{id}", null));
    }

    public async Task<ListResponse<PdpsettingDetailResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PdpsettingDetailResponse>>(HttpMethod.Post, $"/v1/PdpsettingDetail/list", request));
    }

    public async Task<StatusResponse> Add(PdpsettingDetailRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/PdpsettingDetail/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, PdpsettingDetailRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/PdpsettingDetail/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/PdpsettingDetail/delete/{id}", null));
    }

    
}

