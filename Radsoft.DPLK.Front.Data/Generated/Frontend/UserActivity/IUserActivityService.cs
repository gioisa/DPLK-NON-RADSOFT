namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IUserActivityService
{
    Task<ObjectResponse<UserActivityResponse>> Get(Guid id);
    Task<ListResponse<UserActivityResponse>> List(ListRequest request);
    Task<StatusResponse> Add(UserActivityRequest request);
    Task<StatusResponse> Edit(Guid id, UserActivityRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

