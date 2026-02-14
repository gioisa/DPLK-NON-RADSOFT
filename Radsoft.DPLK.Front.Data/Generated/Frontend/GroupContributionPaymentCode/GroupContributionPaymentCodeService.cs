namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupContributionPaymentCodeService : IGroupContributionPaymentCodeService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupContributionPaymentCodeService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupContributionPaymentCodeResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupContributionPaymentCodeResponse>>(HttpMethod.Get, $"/v1/GroupContributionPaymentCode/get/{id}", null));
    }

    public async Task<ListResponse<GroupContributionPaymentCodeResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupContributionPaymentCodeResponse>>(HttpMethod.Post, $"/v1/GroupContributionPaymentCode/list", request));
    }

    public async Task<StatusResponse> Add(GroupContributionPaymentCodeRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContributionPaymentCode/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupContributionPaymentCodeRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupContributionPaymentCode/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContributionPaymentCode/delete/{id}", null));
    }

    
}

