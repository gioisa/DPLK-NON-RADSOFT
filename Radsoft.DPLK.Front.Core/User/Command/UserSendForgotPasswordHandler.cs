using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Command;

internal class UserSendForgotPasswordHandler : IRequestHandler<UserSendForgotPasswordRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IFluentEmailHelper _FluentEmailHelper;
    private readonly ApplicationConfig _Config;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UserSendForgotPasswordHandler(
        ILogger<UserSendForgotPasswordHandler> logger,
        IMediator mediator,
        IFluentEmailHelper fluentEmailHelper,
        IOptions<ApplicationConfig> config,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _FluentEmailHelper = fluentEmailHelper;
        _Config = config.Value;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(UserSendForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var userAccount = await _Context.Entity<Data.Model.UserAccount>()
                .Where(a => a.Email.Trim().ToLower() == request.Email.Trim().ToLower())
                .FirstOrDefaultAsync();

            if (userAccount is null)
            {
                result.NotFound($"User with email {request.Email} not found");
                return result;
            }

            Guid token = Guid.NewGuid();

            var template = await _Context.Entity<Data.Model.DocumentTemplate>()
                .Where(a => a.Code == "FORGOT_PASSWORD" && a.Active)
                .Select(a => a.Value)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var body = template
                .Replace("[name]", userAccount.Email)
                .Replace("[url]", _Config.AppUrl + "Account/ResetPassword?token=" + token)
                .Replace("[action_url]", _Config.AppUrl + "Account/ResetPassword?token=" + token);

            var emailInit = await _FluentEmailHelper.Initialize("DPLK Notification");
            var emailSend = await emailInit
                .To(userAccount.Email)
                .Subject("Reset Password DPLK Account")
                .Body(body, true)
                .SendAsync();

            if (!emailSend.Successful)
            {
                result.Error("Something went wrong while send email", string.Join(",", emailSend.ErrorMessages));
                return result;
            }

            userAccount.Token = token;
            userAccount.TokenExpired = DateTime.Now.AddMinutes(30);
            userAccount.UpdatedAt = DateTime.Now;
            userAccount.UpdatedBy = Guid.Empty.ToString();

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"User Verification :: {GetType().Name}", new AddChangeLogRequest(userAccount.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Something went wrong while commit", commit.Message);

        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Send Forgot Password");
            result.Error("Failed Send Forgot Password", ex.Message);

        }
        return result;
    }
}
