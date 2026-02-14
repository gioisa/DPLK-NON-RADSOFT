namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IPhDpsettingService
{
    Task<ObjectResponse<PhDpsettingResponse>> Get(Guid id);
    Task<ListResponse<PhDpsettingResponse>> List(ListRequest request);
    Task<StatusResponse> Add(PhDpsettingRequest request);
    Task<StatusResponse> Edit(Guid id, PhDpsettingRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

