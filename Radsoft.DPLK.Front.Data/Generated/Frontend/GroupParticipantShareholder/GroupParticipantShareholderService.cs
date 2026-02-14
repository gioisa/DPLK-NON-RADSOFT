namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantShareholderService : IGroupParticipantShareholderService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantShareholderService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantShareholderResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantShareholderResponse>>(HttpMethod.Get, $"/v1/GroupParticipantShareholder/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantShareholderResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantShareholderResponse>>(HttpMethod.Post, $"/v1/GroupParticipantShareholder/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantShareholderRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantShareholder/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantShareholderRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantShareholder/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantShareholder/delete/{id}", null));
    }

    
}

