namespace Radsoft.DPLK.Front.App.Client.Services;

public interface IUserAccountService
{
    Task<ObjectResponse<UserAccountResponse>> Get(Guid id);
    Task<ListResponse<UserAccountResponse>> List(ListRequest request);
    Task<StatusResponse> Add(UserAccountRequest request);
    Task<StatusResponse> Edit(Guid id, UserAccountRequest request);
    Task<StatusResponse> Delete (Guid id);
    Task<StatusResponse> Active(Guid id, bool value);
}

