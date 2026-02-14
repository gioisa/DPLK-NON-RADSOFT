namespace Radsoft.DPLK.Front.App.Client.Services;

public class RiskProfileScoringService : IRiskProfileScoringService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public RiskProfileScoringService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<RiskProfileScoringResponse>> Get(long id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<RiskProfileScoringResponse>>(HttpMethod.Get, $"/v1/RiskProfileScoring/get/{id}", null));
    }

    public async Task<ListResponse<RiskProfileScoringResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<RiskProfileScoringResponse>>(HttpMethod.Post, $"/v1/RiskProfileScoring/list", request));
    }

    public async Task<StatusResponse> Add(RiskProfileScoringRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/RiskProfileScoring/add", request));
    }

    public async Task<StatusResponse> Edit(long id, RiskProfileScoringRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/RiskProfileScoring/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (long id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/RiskProfileScoring/delete/{id}", null));
    }

    
}

