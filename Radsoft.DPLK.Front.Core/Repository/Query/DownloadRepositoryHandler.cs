using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class DownloadRepositoryHandler : IRequestHandler<DownloadRepositoryRequest, ObjectResponse<FileByteModel>>
{
    private readonly ILogger _Logger;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public DownloadRepositoryHandler(
        ILogger<DownloadRepositoryHandler> logger,
        IMemoryCache memoryCache,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _MemoryCache = memoryCache;
        _Context = context;
    }

    public async Task<ObjectResponse<FileByteModel>> Handle(DownloadRepositoryRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<FileByteModel> result = new();
        try
        {
            string cacheKey = $"{CacheKey.Repository}_{request.Id}";

            FileModel file = null;

            if (_MemoryCache.TryGetValue(cacheKey, out FileModel dataCache))
                file = dataCache;
            else
            {
                file = await _Context.Entity<Data.Model.Repository>()
                    .Where(a => a.RepositoryId == request.Id)
                    .Select(a => new FileModel
                    {
                        Filename = a.FileName,
                        MimeType = a.MimeType,
                        Base64 = a.Base64
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (file is null)
                {
                    result.NotFound($"Id Repository {request.Id} Tidak Ditemukan");
                    return result;
                }

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromSeconds(180))
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(3600))
                        .SetPriority(CacheItemPriority.Normal);
                _MemoryCache.Set(cacheKey, file, cacheEntryOptions);
            }

            result.Data = new FileByteModel
            {
                Filename = file.Filename,
                MimeType = file.MimeType,
                File = Convert.FromBase64String(file.Base64)
            };
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Download Repository");
            result.Error("Failed Download Repository", ex.Message);
        }
        return result;
    }
}
