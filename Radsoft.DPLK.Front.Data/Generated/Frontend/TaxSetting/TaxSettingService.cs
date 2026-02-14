namespace Radsoft.DPLK.Front.App.Client.Services;

public class TaxSettingService : ITaxSettingService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public TaxSettingService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<TaxSettingResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<TaxSettingResponse>>(HttpMethod.Get, $"/v1/TaxSetting/get/{id}", null));
    }

    public async Task<ListResponse<TaxSettingResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<TaxSettingResponse>>(HttpMethod.Post, $"/v1/TaxSetting/list", request));
    }

    public async Task<StatusResponse> Add(TaxSettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/TaxSetting/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, TaxSettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/TaxSetting/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/TaxSetting/delete/{id}", null));
    }

    
}

