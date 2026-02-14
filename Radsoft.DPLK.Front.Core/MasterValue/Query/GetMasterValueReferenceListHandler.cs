using Microsoft.Extensions.Caching.Memory;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetMasterValueReferenceListHandler : IRequestHandler<GetMasterValueReferenceListRequest, ListResponse<MasterValueReferenceResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMemoryCache _MemoryCache;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMasterValueReferenceListHandler(
        ILogger<GetMasterValueReferenceListHandler> logger,
        IMapper mapper,
        IMemoryCache memoryCache,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _MemoryCache = memoryCache;
        _Context = context;
    }

    public async Task<ListResponse<MasterValueReferenceResponse>> Handle(GetMasterValueReferenceListRequest request, CancellationToken cancellationToken)
    {
        ListResponse<MasterValueReferenceResponse> result = new();
        try
        {
            var cacheKey = $"{CacheKey.MasterValue}_{request.Type}";
            if (request.ParentId.HasValue)
                cacheKey += $"_{request.ParentId.Value}";

            if (_MemoryCache.TryGetValue(cacheKey, out IEnumerable<MasterValueReferenceResponse> dataCache))
                result.List = [.. dataCache];
            else
            {
                var query = _Context.Entity<Data.Model.MasterValue>()
                    .Where(a =>
                        a.Type == request.Type.ToString() &&
                        a.IsDeleted == false
                    );

                if (request.ParentId.HasValue)
                    query = query.Where(a => a.ParentId == request.ParentId.Value);

                var data = await query
                    .Select(a => new Data.Model.MasterValue
                    {
                        MasterValueId = a.MasterValueId,
                        CoreMasterValueId = a.CoreMasterValueId,
                        Type = a.Type,
                        Code = a.Code,
                        V1 = a.V1,
                        Ordinal = a.Ordinal
                    })
                    .AsNoTracking()
                    .ToListAsync();

                result.List = _Mapper.Map<List<MasterValueReferenceResponse>>(data);

                var memoryCacheOptions = new MemoryCacheEntryOptions()
                    .SetPriority(CacheItemPriority.NeverRemove);

                _MemoryCache.Set(cacheKey, result.List, memoryCacheOptions);
            }

            if (result.List.Count == 0)
            {
                result.NotFound("Master Value not found");
                return result;
            }

            if (request.Id.HasValue)
                result.List = [.. result.List.Where(a => a.Id == request.Id)];

            if (request.CoreId.HasValue)
                result.List = [.. result.List.Where(a => a.CoreId == request.CoreId)];

            if (!string.IsNullOrEmpty(request.Code))
                result.List = [.. result.List.Where(a => a.Code == request.Code)];

            if (!string.IsNullOrEmpty(request.Search))
                result.List = [.. result.List.Where(a => a.Value.Trim().ToLower().Contains(request.Search.Trim().ToLower()))];

            result.List = [.. result.List.OrderBy(a => a.Ordinal).ThenBy(a => a.Code)];
            result.Count = result.List.Count;

            if (request.Start.HasValue && request.Length.HasValue && request.Start.Value > 0 && request.Length.Value > 0)
                result.List = [.. result.List.Skip((request.Start.Value - 1) * request.Length.Value).Take(request.Length.Value)];

            result.Filtered = result.List.Count;
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Reference List Master Value");
            result.Error("Failed Get  Reference List Master Value", ex.Message);
        }
        return result;
    }
}
