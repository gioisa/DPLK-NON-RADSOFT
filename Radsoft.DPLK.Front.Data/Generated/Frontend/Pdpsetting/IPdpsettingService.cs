namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IPdpsettingService
{
    Task<ObjectResponse<PdpsettingResponse>> Get(Guid id);
    Task<ListResponse<PdpsettingResponse>> List(ListRequest request);
    Task<StatusResponse> Add(PdpsettingRequest request);
    Task<StatusResponse> Edit(Guid id, PdpsettingRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

