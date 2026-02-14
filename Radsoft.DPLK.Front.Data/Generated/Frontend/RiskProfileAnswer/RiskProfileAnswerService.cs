namespace Radsoft.DPLK.Front.App.Client.Services;

public class RiskProfileAnswerService : IRiskProfileAnswerService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public RiskProfileAnswerService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<RiskProfileAnswerResponse>> Get(long id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<RiskProfileAnswerResponse>>(HttpMethod.Get, $"/v1/RiskProfileAnswer/get/{id}", null));
    }

    public async Task<ListResponse<RiskProfileAnswerResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<RiskProfileAnswerResponse>>(HttpMethod.Post, $"/v1/RiskProfileAnswer/list", request));
    }

    public async Task<StatusResponse> Add(RiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/RiskProfileAnswer/add", request));
    }

    public async Task<StatusResponse> Edit(long id, RiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/RiskProfileAnswer/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (long id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/RiskProfileAnswer/delete/{id}", null));
    }

    
}

