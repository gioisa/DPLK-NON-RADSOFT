namespace Radsoft.DPLK.Front.App.Client.Services;

public class DocumentPaymentService : IDocumentPaymentService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public DocumentPaymentService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<DocumentPaymentResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<DocumentPaymentResponse>>(HttpMethod.Get, $"/v1/DocumentPayment/get/{id}", null));
    }

    public async Task<ListResponse<DocumentPaymentResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<DocumentPaymentResponse>>(HttpMethod.Post, $"/v1/DocumentPayment/list", request));
    }

    public async Task<StatusResponse> Add(DocumentPaymentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/DocumentPayment/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, DocumentPaymentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/DocumentPayment/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/DocumentPayment/delete/{id}", null));
    }

    
    public async Task<StatusResponse> Active(Guid id, bool value)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/DocumentPayment/active/{id}/{value}", null));
    }
    
}

