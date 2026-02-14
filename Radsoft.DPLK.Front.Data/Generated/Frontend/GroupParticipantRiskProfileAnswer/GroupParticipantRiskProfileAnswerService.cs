namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantRiskProfileAnswerService : IGroupParticipantRiskProfileAnswerService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantRiskProfileAnswerService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantRiskProfileAnswerResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantRiskProfileAnswerResponse>>(HttpMethod.Get, $"/v1/GroupParticipantRiskProfileAnswer/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantRiskProfileAnswerResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantRiskProfileAnswerResponse>>(HttpMethod.Post, $"/v1/GroupParticipantRiskProfileAnswer/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantRiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantRiskProfileAnswer/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantRiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantRiskProfileAnswer/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantRiskProfileAnswer/delete/{id}", null));
    }

    
}

