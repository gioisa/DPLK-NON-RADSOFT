using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Command;

internal class SaveConfigEmailHandler : IRequestHandler<SaveConfigEmailRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SaveConfigEmailHandler(
        ILogger<SaveConfigEmailHandler> logger,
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

    public async Task<StatusResponse> Handle(SaveConfigEmailRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.Config>()
                .Where(a => a.Category == ConfigCategory.EMAIL.ToString())
                .ToListAsync();

            var userAccountId = request.UserAccountId.ToString();

            var smtp = data.FirstOrDefault(a => a.ConfigId == "EMAIL_SMTP");
            var port = data.FirstOrDefault(a => a.ConfigId == "EMAIL_PORT");
            var sender = data.FirstOrDefault(a => a.ConfigId == "EMAIL_SENDER");
            var password = data.FirstOrDefault(a => a.ConfigId == "EMAIL_PASSWORD");

            if (SetValue(ref smtp, request.Smtp, userAccountId))
                _Context.Update(smtp);
            if (SetValue(ref port, request.Port.ToString(), userAccountId))
                _Context.Update(port);
            if (SetValue(ref sender, request.Sender, userAccountId))
                _Context.Update(sender);
            if (SetValue(ref password, request.Password, userAccountId))
                _Context.Update(password);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _MemoryCache.Remove(CacheKey.ConfigEmail);
                _Mediator.Enqueue($"Save Config Email :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Something went wrong while commit", commit.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Save Config Email");
            result.Error("Failed Save Config Email", ex.Message);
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
