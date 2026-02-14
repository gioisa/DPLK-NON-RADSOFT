namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupContributionService : IGroupContributionService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupContributionService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupContributionResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupContributionResponse>>(HttpMethod.Get, $"/v1/GroupContribution/get/{id}", null));
    }

    public async Task<ListResponse<GroupContributionResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupContributionResponse>>(HttpMethod.Post, $"/v1/GroupContribution/list", request));
    }

    public async Task<StatusResponse> Add(GroupContributionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContribution/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupContributionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupContribution/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContribution/delete/{id}", null));
    }

    
}

