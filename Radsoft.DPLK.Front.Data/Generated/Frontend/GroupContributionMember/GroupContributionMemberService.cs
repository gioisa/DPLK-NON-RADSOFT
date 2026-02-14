namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupContributionMemberService : IGroupContributionMemberService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupContributionMemberService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupContributionMemberResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupContributionMemberResponse>>(HttpMethod.Get, $"/v1/GroupContributionMember/get/{id}", null));
    }

    public async Task<ListResponse<GroupContributionMemberResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupContributionMemberResponse>>(HttpMethod.Post, $"/v1/GroupContributionMember/list", request));
    }

    public async Task<StatusResponse> Add(GroupContributionMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContributionMember/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupContributionMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupContributionMember/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContributionMember/delete/{id}", null));
    }

    
}

