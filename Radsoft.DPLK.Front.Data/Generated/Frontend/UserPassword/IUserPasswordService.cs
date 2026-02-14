namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IUserPasswordService
{
    Task<ObjectResponse<UserPasswordResponse>> Get(Guid id);
    Task<ListResponse<UserPasswordResponse>> List(ListRequest request);
    Task<StatusResponse> Add(UserPasswordRequest request);
    Task<StatusResponse> Edit(Guid id, UserPasswordRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

