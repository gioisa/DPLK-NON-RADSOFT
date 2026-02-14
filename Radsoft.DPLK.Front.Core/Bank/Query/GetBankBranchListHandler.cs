using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetBankBranchListHandler : IRequestHandler<GetBankBranchListRequest, ListResponse<BankBranchResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBankBranchListHandler(
        ILogger<GetBankBranchListHandler> logger,
        IMemoryCache memoryCache,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _MemoryCache = memoryCache;
        _Context = context;
    }

    public async Task<ListResponse<BankBranchResponse>> Handle(GetBankBranchListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<BankBranchResponse> result = new();
        try
        {
            string cacheKey = $"{CacheKey.BankBranch}_{request.CoreBankId}";

            if (_MemoryCache.TryGetValue(cacheKey, out IEnumerable<BankBranchResponse> dataCache))
                result.List = [.. dataCache];
            else
            {
                result.List = await _Context.Entity<Data.Model.BankBranch>()
                    .Where(a => a.CoreBankId == request.CoreBankId)
                    .Select(a => new BankBranchResponse
                    {
                        CoreBankBranchId = a.CoreBankBranchId,
                        CoreBankId = a.CoreBankId,
                        Name = a.Name
                    })
                    .AsNoTracking()
                    .ToListAsync();

                var memoryCacheOptions = new MemoryCacheEntryOptions()
                    .SetPriority(CacheItemPriority.NeverRemove);

                _MemoryCache.Set(cacheKey, result.List, memoryCacheOptions);
            }

            if (result.List.Count == 0)
            {
                result.NotFound("Bank Branch not found");
                return result;
            }

            if (request.CoreBankBranchId.HasValue)
                result.List = [.. result.List.Where(a => a.CoreBankBranchId == request.CoreBankBranchId.Value)];

            if (!string.IsNullOrEmpty(request.Search))
                result.List = [.. result.List.Where(a => a.Name.Trim().ToLower().Contains(request.Search.Trim().ToLower()))];

            result.Count = result.List.Count;

            if (request.Start.HasValue && request.Length.HasValue && request.Start.Value > 0 && request.Length.Value > 0)
                result.List = [.. result.List.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value)];

            result.Filtered = result.List.Count;
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Bank List");
            result.Error($"Failed Get Bank List", ex.Message);
        }
        return result;
    }
}
