namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundService : IMappingFundService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MappingFundService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<MappingFundResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<MappingFundResponse>>(HttpMethod.Get, $"/v1/MappingFund/get/{id}", null));
    }

    public async Task<ListResponse<MappingFundResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MappingFundResponse>>(HttpMethod.Post, $"/v1/MappingFund/list", request));
    }

    public async Task<StatusResponse> Add(MappingFundRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/MappingFund/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, MappingFundRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/MappingFund/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/MappingFund/delete/{id}", null));
    }

    
}

