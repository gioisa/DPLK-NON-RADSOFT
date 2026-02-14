namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantChangeRequestService : IParticipantChangeRequestService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantChangeRequestService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ParticipantChangeRequestResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantChangeRequestResponse>>(HttpMethod.Get, $"/v1/ParticipantChangeRequest/get/{id}", null));
    }

    public async Task<ListResponse<ParticipantChangeRequestResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantChangeRequestResponse>>(HttpMethod.Post, $"/v1/ParticipantChangeRequest/list", request));
    }

    public async Task<StatusResponse> Add(ParticipantChangeRequestRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantChangeRequest/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ParticipantChangeRequestRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ParticipantChangeRequest/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ParticipantChangeRequest/delete/{id}", null));
    }

    
}

