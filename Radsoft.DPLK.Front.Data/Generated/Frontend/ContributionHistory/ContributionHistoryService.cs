namespace Radsoft.DPLK.Front.App.Client.Services;

public class ContributionHistoryService : IContributionHistoryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ContributionHistoryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ContributionHistoryResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ContributionHistoryResponse>>(HttpMethod.Get, $"/v1/ContributionHistory/get/{id}", null));
    }

    public async Task<ListResponse<ContributionHistoryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ContributionHistoryResponse>>(HttpMethod.Post, $"/v1/ContributionHistory/list", request));
    }

    public async Task<StatusResponse> Add(ContributionHistoryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/ContributionHistory/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ContributionHistoryRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/ContributionHistory/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/ContributionHistory/delete/{id}", null));
    }

    
}

