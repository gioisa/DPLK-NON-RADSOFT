using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetConfigSettingRequest : IRequest<ObjectResponse<SettingConfig>>
{

}

public class GetConfigSettingHandler : IRequestHandler<GetConfigSettingRequest, ObjectResponse<SettingConfig>>
{
    private readonly ILogger _Logger;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetConfigSettingHandler(
        ILogger<GetConfigSettingHandler> logger,
        IMemoryCache memoryCache,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _MemoryCache = memoryCache;
        _Context = context;
    }

    public async Task<ObjectResponse<SettingConfig>> Handle(GetConfigSettingRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<SettingConfig> result = new();
        try
        {
            string cacheKey = CacheKey.ConfigSetting;
            if (!_MemoryCache.TryGetValue<ObjectResponse<SettingConfig>>(cacheKey, out result))
            {
                result = new ObjectResponse<SettingConfig>();

                var data = await _Context.Entity<Data.Model.Config>()
                    .Where(a => a.Category == ConfigCategory.SETTING.ToString())
                    .Select(a => new
                    {
                        a.ConfigId,
                        a.Value
                    })
                    .ToDictionaryAsync(a => a.ConfigId, a => a.Value);

                result.Data = new SettingConfig
                {
                    IdleTimeMinutes = int.Parse(data["IDLE_TIME_MINUTES"]),
                    MaxLoginRetry = int.Parse(data["MAX_LOGIN_RETRY"]),
                    PasswordDefault = data["PASSWORD_DEFAULT"],
                    PasswordExpiredDays = int.Parse(data["PASSWORD_EXPIRED_DAYS"]),
                    PasswordMinimumLength = int.Parse(data["PASSWORD_MIN_LENGTH"]),
                    PasswordMinimumOneNumber = bool.Parse(data["PASSWORD_MIN_ONE_NUMBER"]),
                    PasswordMinimumSpecialCharacter = bool.Parse(data["PASSWORD_MIN_SPECIAL_CHAR"]),
                    PasswordMinimumUpperLowerCaseLetter = bool.Parse(data["PASSWORD_MIN_UPPER_LOWER"]),
                    PasswordResetFirstLogin = bool.Parse(data["PASSWORD_RESET_FIRST_LOGIN"]),
                    SessionExpiredMinutes = int.Parse(data["SESSION_EXPIRED_MINUTES"]),
                    UserExpiredDays = int.Parse(data["USER_EXPIRED_DAYS"])
                };
                result.OK();

                var memoryCacheOptions = new MemoryCacheEntryOptions()
                    .SetPriority(CacheItemPriority.NeverRemove);

                _MemoryCache.Set(cacheKey, result, memoryCacheOptions);
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Config DPLK Core");
            result.Error("Failed Get Config DPLK Core", ex.Message);
        }
        return result;
    }
}
