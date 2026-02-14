namespace Radsoft.DPLK.Front.App.Client.Services;

public class Pph21ProgressiveRateService : IPph21ProgressiveRateService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public Pph21ProgressiveRateService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<Pph21ProgressiveRateResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Pph21ProgressiveRateResponse>>(HttpMethod.Get, $"/v1/Pph21ProgressiveRate/get/{id}", null));
    }

    public async Task<ListResponse<Pph21ProgressiveRateResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<Pph21ProgressiveRateResponse>>(HttpMethod.Post, $"/v1/Pph21ProgressiveRate/list", request));
    }

    public async Task<StatusResponse> Add(Pph21ProgressiveRateRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Pph21ProgressiveRate/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, Pph21ProgressiveRateRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/Pph21ProgressiveRate/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Pph21ProgressiveRate/delete/{id}", null));
    }

    
}

