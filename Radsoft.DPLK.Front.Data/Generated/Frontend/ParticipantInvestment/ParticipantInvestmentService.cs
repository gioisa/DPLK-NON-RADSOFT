namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantInvestmentService : IParticipantInvestmentService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantInvestmentService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ParticipantInvestmentResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantInvestmentResponse>>(HttpMethod.Get, $"/v1/ParticipantInvestment/get/{id}", null));
    }

    public async Task<ListResponse<ParticipantInvestmentResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantInvestmentResponse>>(HttpMethod.Post, $"/v1/ParticipantInvestment/list", request));
    }

    public async Task<StatusResponse> Add(ParticipantInvestmentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantInvestment/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ParticipantInvestmentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ParticipantInvestment/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ParticipantInvestment/delete/{id}", null));
    }

    
}

