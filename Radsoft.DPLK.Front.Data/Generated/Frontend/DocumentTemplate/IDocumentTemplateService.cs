namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IDocumentTemplateService
{
    Task<ObjectResponse<DocumentTemplateResponse>> Get(Guid id);
    Task<ListResponse<DocumentTemplateResponse>> List(ListRequest request);
    Task<StatusResponse> Add(DocumentTemplateRequest request);
    Task<StatusResponse> Edit(Guid id, DocumentTemplateRequest request);
    Task<StatusResponse> Delete (Guid id);
    Task<StatusResponse> Active(Guid id, bool value);
}

