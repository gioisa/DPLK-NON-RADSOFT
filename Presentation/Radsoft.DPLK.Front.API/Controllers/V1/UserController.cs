using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public class UserController : BaseController<UserController>
{
    [AllowAnonymous]
    [HttpPost(template: "login")]
    public async Task<IActionResult> Index([FromBody] UserLoginRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "registration_individu")]
    public async Task<IActionResult> RegistrationIndividu([FromBody] UserRegistrationIndividuRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "registration_group")]
    public async Task<IActionResult> RegistrationGroup([FromBody] UserRegistrationGroupRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "get_verification_individu")]
    public async Task<IActionResult> GetVerificationIndividu([FromBody] GetUserVerificationIndividuRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "get_verification_group_pic")]
    public async Task<IActionResult> GetVerificationGroupPic([FromBody] GetUserVerificationGroupPicRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "get_verification_group_member")]
    public async Task<IActionResult> GetVerificationGroupMember([FromBody] GetUserVerificationGroupMemberRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "activation_account_individu")]
    public async Task<IActionResult> ActivationAccountIndividu([FromBody] UserActivationAccountIndividuRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "activation_account_group_pic")]
    public async Task<IActionResult> ActivationAccountGroupPic([FromBody] UserActivationAccountGroupPicRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "activation_account_group_member")]
    public async Task<IActionResult> ActivationAccountGroupMember([FromBody] UserActivationAccountGroupMemberRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }


    [HttpPost(template: "list_registration")]
    public async Task<IActionResult> ListRegistration([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetUserRegistrationListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetUserAccountByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetUserAccountListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "registration_verification")]
    public async Task<IActionResult> RegistrationVerification([FromBody] UserRegistrationVerificationOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UserRegistrationVerificationRequest
        {
            UserRegistrationId = request.UserRegistrationId,
            UserAccountId = LoggedUser.User.UserAccountId,
            IsVerified = request.IsVerified
        }), request);
    }

    [AllowAnonymous]
    [HttpPost(template: "send_forgot_password")]
    public async Task<IActionResult> SendForgotPassword([FromBody] UserSendForgotPasswordRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [AllowAnonymous]
    [HttpPost(template: "change_password_by_token")]
    public async Task<IActionResult> ChangePasswordByToken([FromBody] UserChangePasswordByTokenRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }

    [HttpPost(template: "change_password")]
    public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordOuterRequest request)
    {

        return Wrapper(await _Mediator.Send(new UserChangePasswordRequest
        {
            UserAccountId = LoggedUser.User.UserAccountId,
            OldPassword = request.OldPassword,
            NewPassword = request.NewPassword
        }));
    }

    [HttpGet(template: "get_activity_information")]
    public async Task<IActionResult> GetActivityInformation(ParticipantType participantType, long coreParticipantId, bool isPic)
    {
        return Wrapper(await _Mediator.Send(new GetUserActivityInformationRequest
        {
            ParticipantType = participantType,
            CoreParticipantId = coreParticipantId,
            IsPic = isPic
        }));
    }
}
