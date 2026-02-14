namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundItemService : IMappingFundItemService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MappingFundItemService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<MappingFundItemResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<MappingFundItemResponse>>(HttpMethod.Get, $"/v1/MappingFundItem/get/{id}", null));
    }

    public async Task<ListResponse<MappingFundItemResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MappingFundItemResponse>>(HttpMethod.Post, $"/v1/MappingFundItem/list", request));
    }

    public async Task<StatusResponse> Add(MappingFundItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MappingFundItem/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MappingFundItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MappingFundItem/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MappingFundItem/delete/{id}", null));
    }

    
}

