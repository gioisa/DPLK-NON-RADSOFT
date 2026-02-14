using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetProductByCoreIdRequest : IRequest<ObjectResponse<ProductResponse>>
{
    [Required]
    public long CoreId { get; set; }
}

internal class GetProductByCoreIdHandler : IRequestHandler<GetProductByCoreIdRequest, ObjectResponse<ProductResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetProductByCoreIdHandler(
        ILogger<GetProductByCoreIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ProductResponse>> Handle(GetProductByCoreIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ProductResponse> result = new ObjectResponse<ProductResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Product>()
                .Where(d => d.CoreProductId == request.CoreId)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ProductResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Product  Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Product ");
            result.Error("Failed Get Detail Product", ex.Message);
        }
        return result;
    }
}

