namespace Radsoft.DPLK.Front.App.Client.Services;

public class BenefitPaymentService : IBenefitPaymentService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public BenefitPaymentService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<BenefitPaymentResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<BenefitPaymentResponse>>(HttpMethod.Get, $"/v1/BenefitPayment/get/{id}", null));
    }

    public async Task<ListResponse<BenefitPaymentResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<BenefitPaymentResponse>>(HttpMethod.Post, $"/v1/BenefitPayment/list", request));
    }

    public async Task<StatusResponse> Add(BenefitPaymentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/BenefitPayment/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, BenefitPaymentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/BenefitPayment/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/BenefitPayment/delete/{id}", null));
    }

    
}

