namespace Radsoft.DPLK.Front.App.Client.Services;

public class PtkpstatusSettingService : IPtkpstatusSettingService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public PtkpstatusSettingService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<PtkpstatusSettingResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PtkpstatusSettingResponse>>(HttpMethod.Get, $"/v1/PtkpstatusSetting/get/{id}", null));
    }

    public async Task<ListResponse<PtkpstatusSettingResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PtkpstatusSettingResponse>>(HttpMethod.Post, $"/v1/PtkpstatusSetting/list", request));
    }

    public async Task<StatusResponse> Add(PtkpstatusSettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/PtkpstatusSetting/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, PtkpstatusSettingRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/PtkpstatusSetting/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/PtkpstatusSetting/delete/{id}", null));
    }

    
}

