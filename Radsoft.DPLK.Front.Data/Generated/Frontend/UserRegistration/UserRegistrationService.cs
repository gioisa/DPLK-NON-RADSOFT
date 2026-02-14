namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserRegistrationService : IUserRegistrationService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public UserRegistrationService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<UserRegistrationResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<UserRegistrationResponse>>(HttpMethod.Get, $"/v1/UserRegistration/get/{id}", null));
    }

    public async Task<ListResponse<UserRegistrationResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<UserRegistrationResponse>>(HttpMethod.Post, $"/v1/UserRegistration/list", request));
    }

    public async Task<StatusResponse> Add(UserRegistrationRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/UserRegistration/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, UserRegistrationRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/UserRegistration/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/UserRegistration/delete/{id}", null));
    }

    
}

