namespace Radsoft.DPLK.Front.App.Client.Services;

public class BankBranchService : IBankBranchService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public BankBranchService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<BankBranchResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<BankBranchResponse>>(HttpMethod.Get, $"/v1/BankBranch/get/{id}", null));
    }

    public async Task<ListResponse<BankBranchResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<BankBranchResponse>>(HttpMethod.Post, $"/v1/BankBranch/list", request));
    }

    public async Task<StatusResponse> Add(BankBranchRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/BankBranch/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, BankBranchRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/BankBranch/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/BankBranch/delete/{id}", null));
    }

    
}

