namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantBeneficiaryService : IGroupParticipantBeneficiaryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantBeneficiaryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantBeneficiaryResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantBeneficiaryResponse>>(HttpMethod.Get, $"/v1/GroupParticipantBeneficiary/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantBeneficiaryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantBeneficiaryResponse>>(HttpMethod.Post, $"/v1/GroupParticipantBeneficiary/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantBeneficiary/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantBeneficiary/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantBeneficiary/delete/{id}", null));
    }

    
}

