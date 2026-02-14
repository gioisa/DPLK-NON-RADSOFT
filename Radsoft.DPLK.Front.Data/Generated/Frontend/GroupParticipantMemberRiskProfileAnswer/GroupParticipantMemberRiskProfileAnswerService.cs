namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantMemberRiskProfileAnswerService : IGroupParticipantMemberRiskProfileAnswerService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantMemberRiskProfileAnswerService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse>>(HttpMethod.Get, $"/v1/GroupParticipantMemberRiskProfileAnswer/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantMemberRiskProfileAnswerResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantMemberRiskProfileAnswerResponse>>(HttpMethod.Post, $"/v1/GroupParticipantMemberRiskProfileAnswer/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantMemberRiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantMemberRiskProfileAnswer/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantMemberRiskProfileAnswerRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantMemberRiskProfileAnswer/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantMemberRiskProfileAnswer/delete/{id}", null));
    }

    
}

