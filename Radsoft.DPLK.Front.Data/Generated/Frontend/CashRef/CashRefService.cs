namespace Radsoft.DPLK.Front.App.Client.Services;

public class CashRefService : ICashRefService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public CashRefService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<CashRefResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<CashRefResponse>>(HttpMethod.Get, $"/v1/CashRef/get/{id}", null));
    }

    public async Task<ListResponse<CashRefResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<CashRefResponse>>(HttpMethod.Post, $"/v1/CashRef/list", request));
    }

    public async Task<StatusResponse> Add(CashRefRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/CashRef/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, CashRefRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/CashRef/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/CashRef/delete/{id}", null));
    }

    
}

