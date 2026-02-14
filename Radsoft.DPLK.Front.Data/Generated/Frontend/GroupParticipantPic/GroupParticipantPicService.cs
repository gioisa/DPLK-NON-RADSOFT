namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantPicService : IGroupParticipantPicService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantPicService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantPicResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantPicResponse>>(HttpMethod.Get, $"/v1/GroupParticipantPic/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantPicResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantPicResponse>>(HttpMethod.Post, $"/v1/GroupParticipantPic/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantPicRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantPic/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantPicRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantPic/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantPic/delete/{id}", null));
    }

    
}

