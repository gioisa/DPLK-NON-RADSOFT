namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IDocumentPaymentService
{
    Task<ObjectResponse<DocumentPaymentResponse>> Get(Guid id);
    Task<ListResponse<DocumentPaymentResponse>> List(ListRequest request);
    Task<StatusResponse> Add(DocumentPaymentRequest request);
    Task<StatusResponse> Edit(Guid id, DocumentPaymentRequest request);
    Task<StatusResponse> Delete (Guid id);
    Task<StatusResponse> Active(Guid id, bool value);
}

