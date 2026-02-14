namespace Radsoft.DPLK.Front.App.Client.Services;

public class MapUserAccountParticipantService : IMapUserAccountParticipantService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MapUserAccountParticipantService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<MapUserAccountParticipantResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<MapUserAccountParticipantResponse>>(HttpMethod.Get, $"/v1/MapUserAccountParticipant/get/{id}", null));
    }

    public async Task<ListResponse<MapUserAccountParticipantResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MapUserAccountParticipantResponse>>(HttpMethod.Post, $"/v1/MapUserAccountParticipant/list", request));
    }

    public async Task<StatusResponse> Add(MapUserAccountParticipantRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MapUserAccountParticipant/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MapUserAccountParticipantRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MapUserAccountParticipant/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MapUserAccountParticipant/delete/{id}", null));
    }

    
}

