namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantBankAccountService : IParticipantBankAccountService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantBankAccountService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ParticipantBankAccountResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantBankAccountResponse>>(HttpMethod.Get, $"/v1/ParticipantBankAccount/get/{id}", null));
    }

    public async Task<ListResponse<ParticipantBankAccountResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantBankAccountResponse>>(HttpMethod.Post, $"/v1/ParticipantBankAccount/list", request));
    }

    public async Task<StatusResponse> Add(ParticipantBankAccountRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ParticipantBankAccount/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ParticipantBankAccountRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ParticipantBankAccount/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ParticipantBankAccount/delete/{id}", null));
    }

    
}

