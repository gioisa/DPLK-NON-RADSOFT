namespace Radsoft.DPLK.Front.App.Client.Services;

public class InvestmentTransferItemService : IInvestmentTransferItemService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public InvestmentTransferItemService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<InvestmentTransferItemResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<InvestmentTransferItemResponse>>(HttpMethod.Get, $"/v1/InvestmentTransferItem/get/{id}", null));
    }

    public async Task<ListResponse<InvestmentTransferItemResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<InvestmentTransferItemResponse>>(HttpMethod.Post, $"/v1/InvestmentTransferItem/list", request));
    }

    public async Task<StatusResponse> Add(InvestmentTransferItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/InvestmentTransferItem/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, InvestmentTransferItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/InvestmentTransferItem/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/InvestmentTransferItem/delete/{id}", null));
    }

    
}

