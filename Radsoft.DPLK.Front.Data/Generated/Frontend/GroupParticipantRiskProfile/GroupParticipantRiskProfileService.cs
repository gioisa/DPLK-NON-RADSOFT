namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantRiskProfileService : IGroupParticipantRiskProfileService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantRiskProfileService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantRiskProfileResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantRiskProfileResponse>>(HttpMethod.Get, $"/v1/GroupParticipantRiskProfile/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantRiskProfileResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantRiskProfileResponse>>(HttpMethod.Post, $"/v1/GroupParticipantRiskProfile/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantRiskProfileRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantRiskProfile/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantRiskProfileRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantRiskProfile/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantRiskProfile/delete/{id}", null));
    }

    
}

