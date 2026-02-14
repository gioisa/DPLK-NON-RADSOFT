namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserPasswordService : IUserPasswordService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public UserPasswordService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<UserPasswordResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<UserPasswordResponse>>(HttpMethod.Get, $"/v1/UserPassword/get/{id}", null));
    }

    public async Task<ListResponse<UserPasswordResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<UserPasswordResponse>>(HttpMethod.Post, $"/v1/UserPassword/list", request));
    }

    public async Task<StatusResponse> Add(UserPasswordRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/UserPassword/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, UserPasswordRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/UserPassword/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/UserPassword/delete/{id}", null));
    }

    
}

