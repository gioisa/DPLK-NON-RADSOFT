namespace Radsoft.DPLK.Front.App.Client.Services;

public class InvestmentTransferService : IInvestmentTransferService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public InvestmentTransferService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<InvestmentTransferResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<InvestmentTransferResponse>>(HttpMethod.Get, $"/v1/InvestmentTransfer/get/{id}", null));
    }

    public async Task<ListResponse<InvestmentTransferResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<InvestmentTransferResponse>>(HttpMethod.Post, $"/v1/InvestmentTransfer/list", request));
    }

    public async Task<StatusResponse> Add(InvestmentTransferRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/InvestmentTransfer/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, InvestmentTransferRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/InvestmentTransfer/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/InvestmentTransfer/delete/{id}", null));
    }

    
}

