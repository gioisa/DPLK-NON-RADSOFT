namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantRiskProfileService : IParticipantRiskProfileService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantRiskProfileService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ParticipantRiskProfileResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantRiskProfileResponse>>(HttpMethod.Get, $"/v1/ParticipantRiskProfile/get/{id}", null));
    }

    public async Task<ListResponse<ParticipantRiskProfileResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantRiskProfileResponse>>(HttpMethod.Post, $"/v1/ParticipantRiskProfile/list", request));
    }

    public async Task<StatusResponse> Add(ParticipantRiskProfileRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantRiskProfile/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ParticipantRiskProfileRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ParticipantRiskProfile/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ParticipantRiskProfile/delete/{id}", null));
    }

    
}

