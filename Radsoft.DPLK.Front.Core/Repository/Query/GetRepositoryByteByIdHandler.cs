using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetRepositoryByteByIdHandler : IRequestHandler<GetRepositoryByteByIdRequest, ObjectResponse<FileByteModel>>
{
    private readonly ILogger _Logger;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRepositoryByteByIdHandler(
        ILogger<GetRepositoryByteByIdHandler> logger,
        IMemoryCache memoryCache,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _MemoryCache = memoryCache;
        _Context = context;
    }

    public async Task<ObjectResponse<FileByteModel>> Handle(GetRepositoryByteByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<FileByteModel> result = new();
        try
        {
            string cacheKey = $"{CacheKey.Repository}_{request.Id}";

            if (_MemoryCache.TryGetValue(cacheKey, out FileByteModel dataCache))
                result.Data = dataCache;
            else
            {
                var repository = await _Context.Entity<Data.Model.Repository>()
                    .Where(a => a.RepositoryId == request.Id)
                    .Select(a => new
                    {
                        Filename = a.FileName,
                        MimeType = a.MimeType,
                        Base64 = a.Base64
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (repository is null)
                {
                    result.NotFound($"Id Repository {request.Id} Tidak Ditemukan");
                    return result;
                }

                result.Data = new FileByteModel(repository.Filename, repository.MimeType, Convert.FromBase64String(repository.Base64));

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromSeconds(180))
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(3600))
                        .SetPriority(CacheItemPriority.Normal);
                _MemoryCache.Set(cacheKey, result.Data, cacheEntryOptions);
            }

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
