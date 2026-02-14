namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantBeneficiaryService : IParticipantBeneficiaryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantBeneficiaryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ParticipantBeneficiaryResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantBeneficiaryResponse>>(HttpMethod.Get, $"/v1/ParticipantBeneficiary/get/{id}", null));
    }

    public async Task<ListResponse<ParticipantBeneficiaryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantBeneficiaryResponse>>(HttpMethod.Post, $"/v1/ParticipantBeneficiary/list", request));
    }

    public async Task<StatusResponse> Add(ParticipantBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantBeneficiary/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ParticipantBeneficiaryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ParticipantBeneficiary/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ParticipantBeneficiary/delete/{id}", null));
    }

    
}

