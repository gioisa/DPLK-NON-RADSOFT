namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantAddressService : IParticipantAddressService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantAddressService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ParticipantAddressResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantAddressResponse>>(HttpMethod.Get, $"/v1/ParticipantAddress/get/{id}", null));
    }

    public async Task<ListResponse<ParticipantAddressResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantAddressResponse>>(HttpMethod.Post, $"/v1/ParticipantAddress/list", request));
    }

    public async Task<StatusResponse> Add(ParticipantAddressRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantAddress/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ParticipantAddressRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ParticipantAddress/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ParticipantAddress/delete/{id}", null));
    }

    
}

