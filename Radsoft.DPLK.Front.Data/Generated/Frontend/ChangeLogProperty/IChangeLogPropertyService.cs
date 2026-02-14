namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IChangeLogPropertyService
{
    Task<ObjectResponse<ChangeLogPropertyResponse>> Get(Guid id);
    Task<ListResponse<ChangeLogPropertyResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ChangeLogPropertyRequest request);
    Task<StatusResponse> Edit(Guid id, ChangeLogPropertyRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

