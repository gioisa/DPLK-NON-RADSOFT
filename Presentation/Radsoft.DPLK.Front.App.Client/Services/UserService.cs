namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class UserRegistrationVerificationRequest
{
    public Guid UserRegistrationId { get; set; }
    public bool IsVerified { get; set; }
}

public class UserChangePasswordRequest
{
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
}
#endregion

#region Response
public class UserRegistrationResponse
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public string PhoneNumber { get; set; }
    public StatusApproval Status { get; set; }
}

public class UserAccountResponse
{
    public Guid Id { get; set; }
    public UserRole Role { get; set; }
    public int AccessFailedCount { get; set; }
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Email { get; set; }
    public bool Locked { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GetUserActivityInformationResponse
{
    public DateTime? DateJoined { get; set; }
    public DateTime? LastLogin { get; set; }
}
#endregion

public interface IUserService
{
    Task<ListResponse<UserRegistrationResponse>> ListRegistration(ListRequest request);
    Task<ObjectResponse<UserAccountResponse>> Get(Guid id);
    Task<ListResponse<UserAccountResponse>> List(ListRequest request);
    Task<StatusResponse> RegistrationVerification(UserRegistrationVerificationRequest request);
    Task<ObjectResponse<GetUserActivityInformationResponse>> GetActivityInformation(ParticipantType participantType, long coreParticipantId, bool isPic);
    Task<StatusResponse> ChangePassword(UserChangePasswordRequest request);
}

public class UserService : IUserService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public UserService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ListResponse<UserRegistrationResponse>> ListRegistration(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<UserRegistrationResponse>>(HttpMethod.Post,  $"/v1/User/list_registration", request));
    }

    public async Task<ObjectResponse<UserAccountResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<UserAccountResponse>>(HttpMethod.Get, $"/v1/User/get/{id}", null));
    }

    public async Task<ListResponse<UserAccountResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<UserAccountResponse>>(HttpMethod.Post, $"/v1/User/list", request));
    }

    public async Task<StatusResponse> RegistrationVerification(UserRegistrationVerificationRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, "/v1/User/registration_verification", request));
    }

    public async Task<ObjectResponse<GetUserActivityInformationResponse>> GetActivityInformation(ParticipantType participantType, long coreParticipantId, bool isPic)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GetUserActivityInformationResponse>>(HttpMethod.Get, $"/v1/User/get_activity_information?participantType={participantType}&coreParticipantId={coreParticipantId}&isPic={isPic}", null));
    }

    public async Task<StatusResponse> ChangePassword(UserChangePasswordRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/User/change_password", request));
    }
}
