namespace Radsoft.DPLK.Front.App.Client.Services;

public class ActuarialService : IActuarialService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ActuarialService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ActuarialResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ActuarialResponse>>(HttpMethod.Get, $"/v1/Actuarial/get/{id}", null));
    }

    public async Task<ListResponse<ActuarialResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ActuarialResponse>>(HttpMethod.Post, $"/v1/Actuarial/list", request));
    }

    public async Task<StatusResponse> Add(ActuarialRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Actuarial/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, ActuarialRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/Actuarial/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Actuarial/delete/{id}", null));
    }

    
}

