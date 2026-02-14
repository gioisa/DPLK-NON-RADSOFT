using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetConfigEmailRequest : IRequest<ObjectResponse<EmailConfig>>
{

}

internal class GetConfigEmailHandler : IRequestHandler<GetConfigEmailRequest, ObjectResponse<EmailConfig>>
{
    private readonly ILogger _Logger;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetConfigEmailHandler(
        ILogger<GetConfigEmailHandler> logger,
        IMemoryCache memoryCache,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _MemoryCache = memoryCache;
        _Context = context;
    }

    public async Task<ObjectResponse<EmailConfig>> Handle(GetConfigEmailRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<EmailConfig> result = new();
        try
        {
            string cacheKey = CacheKey.ConfigDplkCore;
            if (!_MemoryCache.TryGetValue<ObjectResponse<EmailConfig>>(cacheKey, out result))
            {
                result = new ObjectResponse<EmailConfig>();

                var data = await _Context.Entity<Data.Model.Config>()
                    .Where(a => a.Category == ConfigCategory.EMAIL.ToString())
                    .Select(a => new
                    {
                        a.ConfigId,
                        a.Value
                    })
                    .ToDictionaryAsync(a => a.ConfigId, a => a.Value);

                result.Data = new EmailConfig
                {
                    Smtp = data["EMAIL_SMTP"],
                    Sender = data["EMAIL_SENDER"],
                    Password = data["EMAIL_PASSWORD"],
                    Port = int.Parse(data["EMAIL_PORT"])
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
