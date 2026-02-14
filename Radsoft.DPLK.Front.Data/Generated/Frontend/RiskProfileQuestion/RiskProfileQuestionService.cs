namespace Radsoft.DPLK.Front.App.Client.Services;

public class RiskProfileQuestionService : IRiskProfileQuestionService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public RiskProfileQuestionService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<RiskProfileQuestionResponse>> Get(long id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<RiskProfileQuestionResponse>>(HttpMethod.Get, $"/v1/RiskProfileQuestion/get/{id}", null));
    }

    public async Task<ListResponse<RiskProfileQuestionResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<RiskProfileQuestionResponse>>(HttpMethod.Post, $"/v1/RiskProfileQuestion/list", request));
    }

    public async Task<StatusResponse> Add(RiskProfileQuestionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/RiskProfileQuestion/add", request));
    }

    public async Task<StatusResponse> Edit(long id, RiskProfileQuestionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/RiskProfileQuestion/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (long id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/RiskProfileQuestion/delete/{id}", null));
    }

    
}

