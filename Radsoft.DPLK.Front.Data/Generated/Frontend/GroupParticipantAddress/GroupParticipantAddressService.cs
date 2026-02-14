namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantAddressService : IGroupParticipantAddressService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantAddressService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantAddressResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantAddressResponse>>(HttpMethod.Get, $"/v1/GroupParticipantAddress/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantAddressResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantAddressResponse>>(HttpMethod.Post, $"/v1/GroupParticipantAddress/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantAddressRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantAddress/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantAddressRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantAddress/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantAddress/delete/{id}", null));
    }

    
}

