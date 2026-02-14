namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantBodService : IGroupParticipantBodService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantBodService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantBodResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantBodResponse>>(HttpMethod.Get, $"/v1/GroupParticipantBod/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantBodResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantBodResponse>>(HttpMethod.Post, $"/v1/GroupParticipantBod/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantBodRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantBod/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantBodRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantBod/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantBod/delete/{id}", null));
    }

    
}

