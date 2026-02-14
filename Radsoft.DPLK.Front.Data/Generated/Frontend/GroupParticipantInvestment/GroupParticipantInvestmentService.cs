namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantInvestmentService : IGroupParticipantInvestmentService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantInvestmentService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantInvestmentResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantInvestmentResponse>>(HttpMethod.Get, $"/v1/GroupParticipantInvestment/get/{id}", null));
    }

    public async Task<ListResponse<GroupParticipantInvestmentResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantInvestmentResponse>>(HttpMethod.Post, $"/v1/GroupParticipantInvestment/list", request));
    }

    public async Task<StatusResponse> Add(GroupParticipantInvestmentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipantInvestment/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupParticipantInvestmentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipantInvestment/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupParticipantInvestment/delete/{id}", null));
    }

    
}

