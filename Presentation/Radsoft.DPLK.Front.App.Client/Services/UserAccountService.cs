namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class UserRegistrationIndividuRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class UserRegistrationGroupRequest
{
    public string Email { get; set; }
    public string CompanyName { get; set; }
    public string PicName { get; set; }
    public string PicPhoneNumber { get; set; }
}

public class GetUserVerificationIndividuRequest
{
    public string Email { get; set; }
    public string IdCardNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
}

public class GetUserVerificationGroupPicRequest
{
    public string PicNip { get; set; }
    public string PicEmail { get; set; }
    public string CompanyEmail { get; set; }
}

public class GetUserVerificationGroupMemberRequest
{
    public string Nip { get; set; }
    public string Email { get; set; }
    public DateTime DateOfBirth { get; set; }
}

public class UserActivationAccountIndividuRequest
{
    public long ParticipantId { get; set; }
    public string Status { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}

public class UserActivationAccountGroupPicRequest
{
    public long ParticipantGroupId { get; set; }
    public long ParticipantPicId { get; set; }
    public string Status { get; set; }
    public string PicEmail { get; set; }
    public string Password { get; set; }
}

public class UserActivationAccountGroupMemberRequest
{
    public long ParticipantGroupId { get; set; }
    public long ParticipantMemberId { get; set; }
    public string Status { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}

public class UserSendForgotPasswordRequest
{
    public string Email { get; set; }
}

public class UserChangePasswordByTokenRequest
{
    public Guid Token { get; set; }
    public string NewPassword { get; set; }
}
#endregion

#region Response
public class GetUserVerificationIndividuResponse
{
    public long ParticipantId { get; set; }
    public string ParticipantName { get; set; }
    public string IdCardNumber { get; set; }
    public string PlaceOfBirth { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; }
    public string Religion { get; set; }
    public string Address { get; set; }
    public string Status { get; set; }
}

public class GetUserVerificationGroupPicResponse
{
    public long ParticipantGroupId { get; set; }
    public long ParticipantPicId { get; set; }
    public string PicName { get; set; }
    public string PicEmail { get; set; }
    public string PicNip { get; set; }
    public string CompanyName { get; set; }
    public string CompanyEmail { get; set; }
    public string Status { get; set; }
}

public class GetUserVerificationGroupMemberResponse
{
    public long ParticipantMemberId { get; set; }
    public long ParticipantGroupId { get; set; }
    public string MemberName { get; set; }
    public string MemberEmail { get; set; }
    public string MemberNip { get; set; }
    public DateTime MemberDateOfBirth { get; set; }
    public string CompanyName { get; set; }
    public string CompanyEmail { get; set; }
    public string Status { get; set; }
}
#endregion

public interface IUserAccountService
{
    Task<ObjectResponse<LoggedUserModel>> Login(string username, string password, string baseUrl);
    Task<StatusResponse> RegistrationIndividu(UserRegistrationIndividuRequest request, string baseUrl);
    Task<StatusResponse> RegistrationGroup(UserRegistrationGroupRequest request, string baseUrl);
    Task<ObjectResponse<GetUserVerificationIndividuResponse>> GetVerificationIndividu(GetUserVerificationIndividuRequest request, string baseUrl);
    Task<ObjectResponse<GetUserVerificationGroupPicResponse>> GetVerificationGroupPic(GetUserVerificationGroupPicRequest request, string baseUrl);
    Task<ObjectResponse<GetUserVerificationGroupMemberResponse>> GetVerificationGroupMember(GetUserVerificationGroupMemberRequest request, string baseUrl);
    Task<StatusResponse> ActivationAccountIndividu(UserActivationAccountIndividuRequest request, string baseUrl);
    Task<StatusResponse> ActivationAccountGroupPic(UserActivationAccountGroupPicRequest request, string baseUrl);
    Task<StatusResponse> ActivationAccountGroupMember(UserActivationAccountGroupMemberRequest request, string baseUrl);
    Task<StatusResponse> SendForgotPassword(UserSendForgotPasswordRequest request, string baseUrl);
    Task<StatusResponse> ChangePasswordByToken(UserChangePasswordByTokenRequest request, string baseUrl);
}

public class UserAccountService : IUserAccountService
{
    #region Fields and Constructor
    private readonly IHttpRequestHelper _HttpRequestHelper;

    public UserAccountService(IHttpRequestHelper httpRequestHelper)
    {
        _HttpRequestHelper = httpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<LoggedUserModel>> Login(string username, string password, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<ObjectResponse<LoggedUserModel>>(HttpMethod.Post, null, $"{baseUrl}/v1/User/login", new
        {
            Username = username,
            Password = password
        }));
    }

    public async Task<StatusResponse> RegistrationIndividu(UserRegistrationIndividuRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, null, $"{baseUrl}/v1/User/registration_individu", request));
    }

    public async Task<StatusResponse> RegistrationGroup(UserRegistrationGroupRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, null, $"{baseUrl}/v1/User/registration_group", request));
    }

    public async Task<ObjectResponse<GetUserVerificationIndividuResponse>> GetVerificationIndividu(GetUserVerificationIndividuRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<ObjectResponse<GetUserVerificationIndividuResponse>>(HttpMethod.Post, null, $"{baseUrl}/v1/User/get_verification_individu", request));
    }

    public async Task<ObjectResponse<GetUserVerificationGroupPicResponse>> GetVerificationGroupPic(GetUserVerificationGroupPicRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<ObjectResponse<GetUserVerificationGroupPicResponse>>(HttpMethod.Post, null, $"{baseUrl}/v1/User/get_verification_group_pic", request));
    }

    public async Task<ObjectResponse<GetUserVerificationGroupMemberResponse>> GetVerificationGroupMember(GetUserVerificationGroupMemberRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<ObjectResponse<GetUserVerificationGroupMemberResponse>>(HttpMethod.Post, null, $"{baseUrl}/v1/User/get_verification_group_member", request));
    }

    public async Task<StatusResponse> ActivationAccountIndividu(UserActivationAccountIndividuRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, null, $"{baseUrl}/v1/User/activation_account_individu", request));
    }

    public async Task<StatusResponse> ActivationAccountGroupPic(UserActivationAccountGroupPicRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, null, $"{baseUrl}/v1/User/activation_account_group_pic", request));
    }

    public async Task<StatusResponse> ActivationAccountGroupMember(UserActivationAccountGroupMemberRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, null, $"{baseUrl}/v1/User/activation_account_group_member", request));
    }

    public async Task<StatusResponse> SendForgotPassword(UserSendForgotPasswordRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, null, $"{baseUrl}/v1/User/send_forgot_password", request));
    }

    public async Task<StatusResponse> ChangePasswordByToken(UserChangePasswordByTokenRequest request, string baseUrl)
    {
        return _HttpRequestHelper.Response(await _HttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, null, $"{baseUrl}/v1/User/change_password_by_token", request));
    }

    
}
