namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserAccountService : IUserAccountService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public UserAccountService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<UserAccountResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<UserAccountResponse>>(HttpMethod.Get, $"/v1/UserAccount/get/{id}", null));
    }

    public async Task<ListResponse<UserAccountResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<UserAccountResponse>>(HttpMethod.Post, $"/v1/UserAccount/list", request));
    }

    public async Task<StatusResponse> Add(UserAccountRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/UserAccount/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, UserAccountRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/UserAccount/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/UserAccount/delete/{id}", null));
    }

    
    public async Task<StatusResponse> Active(Guid id, bool value)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/UserAccount/active/{id}/{value}", null));
    }
    
}

