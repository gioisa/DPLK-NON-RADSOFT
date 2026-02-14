namespace Radsoft.DPLK.Front.Core.Command;

internal class UserChangePasswordHandler : IRequestHandler<UserChangePasswordRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly IValidateHelper _ValidateHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserChangePasswordHandler(
        ILogger<UserChangePasswordHandler> logger,
        IMediator mediator,
        IPasswordHasherHelper passwordHasherHelper,
        IValidateHelper validateHelper,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _PasswordHasherHelper = passwordHasherHelper;
        _ValidateHelper = validateHelper;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UserChangePasswordRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var config = await _Mediator.Send(new GetConfigSettingRequest());
            if (!config.Succeeded)
                throw new Exception(config.GetErrorMessage());

            if (request.NewPassword == config.Data.PasswordDefault)
            {
                result.BadRequest("Cannot use default password");
                return result;
            }

            var validatePassword = await _ValidateHelper.Password(request.NewPassword);
            if (!validatePassword.Success)
            {
                result.BadRequest(validatePassword.Message);
                return result;
            }

            var userAccount = await _Context.Entity<Data.Model.UserAccount>()
                .Where(a => a.UserAccountId == request.UserAccountId)
                .FirstOrDefaultAsync();

            if (userAccount is null)
            {
                result.NotFound();
                return result;
            }

            if (!_PasswordHasherHelper.Verify(request.OldPassword, userAccount.PasswordHash))
            {
                result.BadRequest("Old Password is Wrong!");
                return result;
            }

            var newPasswordHash = _PasswordHasherHelper.Hash(request.NewPassword);

            userAccount.PasswordHash = newPasswordHash;
            userAccount.AccessFailedCount = 0;
            userAccount.Locked = false;
            userAccount.Active = true;
            userAccount.UpdatedAt = DateTime.Now;
            userAccount.UpdatedBy = userAccount.UserAccountId.ToString();

            var commit = await _Context.UpdateSave(userAccount);
            if (commit.Success)
                result.OK();
            else
                result.Error("Something went wrong while commit", commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Use Change Password by Token");
            result.Error("Failed Use Change Password by Token", ex.Message);
        }
        return result;
    }
}

