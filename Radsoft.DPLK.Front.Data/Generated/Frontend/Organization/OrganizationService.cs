namespace Radsoft.DPLK.Front.App.Client.Services;

public class OrganizationService : IOrganizationService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public OrganizationService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<OrganizationResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<OrganizationResponse>>(HttpMethod.Get, $"/v1/Organization/get/{id}", null));
    }

    public async Task<ListResponse<OrganizationResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<OrganizationResponse>>(HttpMethod.Post, $"/v1/Organization/list", request));
    }

    public async Task<StatusResponse> Add(OrganizationRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Organization/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, OrganizationRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/Organization/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Organization/delete/{id}", null));
    }

    
}

