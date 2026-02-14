namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantRiskProfileAnswerService : IParticipantRiskProfileAnswerService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantRiskProfileAnswerService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ParticipantRiskProfileAnswerResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantRiskProfileAnswerResponse>>(HttpMethod.Get, $"/v1/ParticipantRiskProfileAnswer/get/{id}", null));
    }

    public async Task<ListResponse<ParticipantRiskProfileAnswerResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantRiskProfileAnswerResponse>>(HttpMethod.Post, $"/v1/ParticipantRiskProfileAnswer/list", request));
    }

    public async Task<StatusResponse> Add(ParticipantRiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantRiskProfileAnswer/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ParticipantRiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ParticipantRiskProfileAnswer/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ParticipantRiskProfileAnswer/delete/{id}", null));
    }

    
}

