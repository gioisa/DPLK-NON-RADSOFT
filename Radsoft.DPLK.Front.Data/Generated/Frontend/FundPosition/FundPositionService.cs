namespace Radsoft.DPLK.Front.App.Client.Services;

public class FundPositionService : IFundPositionService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public FundPositionService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<FundPositionResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<FundPositionResponse>>(HttpMethod.Get, $"/v1/FundPosition/get/{id}", null));
    }

    public async Task<ListResponse<FundPositionResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<FundPositionResponse>>(HttpMethod.Post, $"/v1/FundPosition/list", request));
    }

    public async Task<StatusResponse> Add(FundPositionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/FundPosition/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, FundPositionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/FundPosition/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/FundPosition/delete/{id}", null));
    }

    
}

