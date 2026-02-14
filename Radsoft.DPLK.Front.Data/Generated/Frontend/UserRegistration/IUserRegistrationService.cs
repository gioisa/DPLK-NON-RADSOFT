namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IUserRegistrationService
{
    Task<ObjectResponse<UserRegistrationResponse>> Get(Guid id);
    Task<ListResponse<UserRegistrationResponse>> List(ListRequest request);
    Task<StatusResponse> Add(UserRegistrationRequest request);
    Task<StatusResponse> Edit(Guid id, UserRegistrationRequest request);
    Task<StatusResponse> Delete (Guid id);
    
}

