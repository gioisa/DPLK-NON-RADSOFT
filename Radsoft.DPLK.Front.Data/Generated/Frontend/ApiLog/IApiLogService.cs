namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IApiLogService
{
    Task<ObjectResponse<ApiLogResponse>> Get(Guid id);
    Task<ListResponse<ApiLogResponse>> List(ListRequest request);
    Task<StatusResponse> Add(ApiLogRequest request);
    Task<StatusResponse> Edit(Guid id, ApiLogRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

