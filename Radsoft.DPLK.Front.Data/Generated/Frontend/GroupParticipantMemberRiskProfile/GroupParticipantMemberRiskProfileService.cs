namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantMemberRiskProfileService : IGroupParticipantMemberRiskProfileService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantMemberRiskProfileService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantMemberRiskProfileResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantMemberRiskProfileResponse>>(HttpMethod.Get, $"/v1/GroupParticipantMemberRiskProfile/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantMemberRiskProfileResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantMemberRiskProfileResponse>>(HttpMethod.Post, $"/v1/GroupParticipantMemberRiskProfile/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantMemberRiskProfileRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantMemberRiskProfile/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantMemberRiskProfileRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantMemberRiskProfile/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantMemberRiskProfile/delete/{id}", null));
    }

    
}

