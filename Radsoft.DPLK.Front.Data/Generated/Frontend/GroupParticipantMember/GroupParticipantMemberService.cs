namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantMemberService : IGroupParticipantMemberService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantMemberService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantMemberResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantMemberResponse>>(HttpMethod.Get, $"/v1/GroupParticipantMember/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantMemberResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantMemberResponse>>(HttpMethod.Post, $"/v1/GroupParticipantMember/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantMember/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantMember/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantMember/delete/{id}", null));
    }

    
}

