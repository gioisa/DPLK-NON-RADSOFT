using Microsoft.EntityFrameworkCore;


namespace Radsoft.DPLK.Front.Core.User.Command;

internal class UserChangePasswordByTokenHandler : IRequestHandler<UserChangePasswordByTokenRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly IValidateHelper _ValidateHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserChangePasswordByTokenHandler(
        ILogger<UserChangePasswordByTokenHandler> logger,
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

    public async Task<StatusResponse> Handle(UserChangePasswordByTokenRequest request, CancellationToken cancellationToken)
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
                .Where(a => a.Token == request.Token)
                .Include(a => a.UserPassword
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(1)
                )
                .FirstOrDefaultAsync();

            if (userAccount is null)
            {
                result.NotFound("user not found with current token, please request forgot password again");
                return result;
            }

            if (userAccount.TokenExpired.HasValue && userAccount.TokenExpired.Value < DateTime.Now)
            {
                result.BadRequest("Token change password has expired, please request forgot password again");
                return result;
            }

            var newPasswordHash = _PasswordHasherHelper.Hash(request.NewPassword);

            if (userAccount.UserPassword != null && userAccount.UserPassword.Count > 0 && userAccount.UserPassword.Any(a => a.PasswordHash == newPasswordHash))
            {
                result.BadRequest($"Password baru tidak boleh sama dengan password terakhir!");
                return result;
            }

            userAccount.PasswordHash = newPasswordHash;
            userAccount.Token = Guid.NewGuid();
            userAccount.TokenExpired = null;
            userAccount.UpdatedAt = DateTime.Now;
            userAccount.UpdatedBy = userAccount.UserAccountId.ToString();
            userAccount.UserPassword.Add(new Data.Model.UserPassword
            {
                CreatedAt = DateTime.Now,
                CreatedBy = userAccount.UserAccountId.ToString(),
                PasswordHash = newPasswordHash
            });

            _Context.Update(userAccount);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(userAccount.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Something went wrong while commit", commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Change Password by Token");
            result.Error("Failed Change Password by Token", ex.Message);
        }
        return result;
    }
}
