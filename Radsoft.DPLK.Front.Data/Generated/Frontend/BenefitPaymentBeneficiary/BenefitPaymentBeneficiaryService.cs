namespace Radsoft.DPLK.Front.App.Client.Services;

public class BenefitPaymentBeneficiaryService : IBenefitPaymentBeneficiaryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public BenefitPaymentBeneficiaryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<BenefitPaymentBeneficiaryResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<BenefitPaymentBeneficiaryResponse>>(HttpMethod.Get, $"/v1/BenefitPaymentBeneficiary/get/{id}", null));
    }

    public async Task<ListResponse<BenefitPaymentBeneficiaryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<BenefitPaymentBeneficiaryResponse>>(HttpMethod.Post, $"/v1/BenefitPaymentBeneficiary/list", request));
    }

    public async Task<StatusResponse> Add(BenefitPaymentBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/BenefitPaymentBeneficiary/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, BenefitPaymentBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/BenefitPaymentBeneficiary/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/BenefitPaymentBeneficiary/delete/{id}", null));
    }

    
}

