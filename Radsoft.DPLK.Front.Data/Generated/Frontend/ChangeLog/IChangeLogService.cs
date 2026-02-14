namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IChangeLogService
{
    Task<ObjectResponse<ChangeLogResponse>> Get(Guid id);
    Task<ListResponse<ChangeLogResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ChangeLogRequest request);
    Task<StatusResponse> Edit(Guid id, ChangeLogRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

