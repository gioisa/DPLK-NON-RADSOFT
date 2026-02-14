namespace Radsoft.DPLK.Front.App.Client.Services;

public class UserActivityService : IUserActivityService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public UserActivityService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<UserActivityResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<UserActivityResponse>>(HttpMethod.Get, $"/v1/UserActivity/get/{id}", null));
    }

    public async Task<ListResponse<UserActivityResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<UserActivityResponse>>(HttpMethod.Post, $"/v1/UserActivity/list", request));
    }

    public async Task<StatusResponse> Add(UserActivityRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/UserActivity/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, UserActivityRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/UserActivity/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/UserActivity/delete/{id}", null));
    }

    
}

