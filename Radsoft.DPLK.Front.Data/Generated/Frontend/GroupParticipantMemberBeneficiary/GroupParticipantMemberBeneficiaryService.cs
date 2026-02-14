namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantMemberBeneficiaryService : IGroupParticipantMemberBeneficiaryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantMemberBeneficiaryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantMemberBeneficiaryResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantMemberBeneficiaryResponse>>(HttpMethod.Get, $"/v1/GroupParticipantMemberBeneficiary/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantMemberBeneficiaryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantMemberBeneficiaryResponse>>(HttpMethod.Post, $"/v1/GroupParticipantMemberBeneficiary/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantMemberBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantMemberBeneficiary/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantMemberBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantMemberBeneficiary/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantMemberBeneficiary/delete/{id}", null));
    }

    
}

