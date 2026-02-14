using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Command;

internal class SaveConfigSettingHandler : IRequestHandler<SaveConfigSettingRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SaveConfigSettingHandler(
        ILogger<SaveConfigSettingHandler> logger,
        IMediator mediator,
        IMemoryCache memoryCache,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _MemoryCache = memoryCache;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(SaveConfigSettingRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.Config>()
                .Where(a => a.Category == ConfigCategory.SETTING.ToString())
                .ToListAsync();

            var userAccountId = request.UserAccountId.ToString();

            var idleTimeMinutes = data.FirstOrDefault(a => a.ConfigId == "IDLE_TIME_MINUTES");
            var maxLoginRetry = data.FirstOrDefault(a => a.ConfigId == "MAX_LOGIN_RETRY");
            var passwordDefault = data.FirstOrDefault(a => a.ConfigId == "PASSWORD_DEFAULT");
            var passwordExpiredDays = data.FirstOrDefault(a => a.ConfigId == "PASSWORD_EXPIRED_DAYS");
            var passwordMinLength = data.FirstOrDefault(a => a.ConfigId == "PASSWORD_MIN_LENGTH");
            var passwordMinOneNumber = data.FirstOrDefault(a => a.ConfigId == "PASSWORD_MIN_ONE_NUMBER");
            var passwordMinSpecialChar = data.FirstOrDefault(a => a.ConfigId == "PASSWORD_MIN_SPECIAL_CHAR");
            var passwordMinUpperLower = data.FirstOrDefault(a => a.ConfigId == "PASSWORD_MIN_UPPER_LOWER");
            var passwordResetFirstLogin = data.FirstOrDefault(a => a.ConfigId == "PASSWORD_RESET_FIRST_LOGIN");
            var sessionExpiredMinutes = data.FirstOrDefault(a => a.ConfigId == "SESSION_EXPIRED_MINUTES");
            var userExpiredDays = data.FirstOrDefault(a => a.ConfigId == "USER_EXPIRED_DAYS");

            if (SetValue(ref idleTimeMinutes, request.IdleTimeMinutes.ToString(), userAccountId))
                _Context.Update(idleTimeMinutes);
            if (SetValue(ref maxLoginRetry, request.MaxLoginRetry.ToString(), userAccountId))
                _Context.Update(maxLoginRetry);
            if (SetValue(ref passwordDefault, request.PasswordDefault, userAccountId))
                _Context.Update(passwordDefault);
            if (SetValue(ref passwordExpiredDays, request.PasswordExpiredDays.ToString(), userAccountId))
                _Context.Update(passwordExpiredDays);
            if (SetValue(ref passwordMinLength, request.PasswordMinimumLength.ToString(), userAccountId))
                _Context.Update(passwordMinLength);
            if (SetValue(ref passwordMinOneNumber, request.PasswordMinimumOneNumber.ToString(), userAccountId))
                _Context.Update(passwordMinOneNumber);
            if (SetValue(ref passwordMinSpecialChar, request.PasswordMinimumSpecialCharacter.ToString(), userAccountId))
                _Context.Update(passwordMinSpecialChar);
            if (SetValue(ref passwordMinUpperLower, request.PasswordMinimumUpperLowerCaseLetter.ToString(), userAccountId))
                _Context.Update(passwordMinUpperLower);
            if (SetValue(ref passwordResetFirstLogin, request.PasswordResetFirstLogin.ToString(), userAccountId))
                _Context.Update(passwordResetFirstLogin);
            if (SetValue(ref sessionExpiredMinutes, request.SessionExpiredMinutes.ToString(), userAccountId))
                _Context.Update(sessionExpiredMinutes);
            if (SetValue(ref userExpiredDays, request.UserExpiredDays.ToString(), userAccountId))
                _Context.Update(userExpiredDays);
            
            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _MemoryCache.Remove(CacheKey.ConfigSetting);
                _Mediator.Enqueue($"Save Config Setting :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Something went wrong while commit", commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Save Config Setting");
            result.Error("Failed Save Config Setting", ex.Message);
        }
        return result;
    }

    private bool SetValue(ref Data.Model.Config config, string value, string userAccountId)
    {
        if (config.Value != value)
        {
            config.Value = value;
            config.UpdatedAt = DateTime.Now;
            config.UpdatedBy = userAccountId;
            return true;
        }
        else
            return false;
    }
}
