namespace Radsoft.DPLK.Front.App.Client.Services;

public class DocumentTemplateService : IDocumentTemplateService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public DocumentTemplateService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<DocumentTemplateResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<DocumentTemplateResponse>>(HttpMethod.Get, $"/v1/DocumentTemplate/get/{id}", null));
    }

    public async Task<ListResponse<DocumentTemplateResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<DocumentTemplateResponse>>(HttpMethod.Post, $"/v1/DocumentTemplate/list", request));
    }

    public async Task<StatusResponse> Add(DocumentTemplateRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/DocumentTemplate/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, DocumentTemplateRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/DocumentTemplate/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/DocumentTemplate/delete/{id}", null));
    }

    
    public async Task<StatusResponse> Active(Guid id, bool value)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/DocumentTemplate/active/{id}/{value}", null));
    }
    
}

