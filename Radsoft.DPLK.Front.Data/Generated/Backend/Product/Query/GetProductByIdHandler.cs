using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetProductByIdRequest : IRequest<ObjectResponse<ProductResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetProductByIdHandler : IRequestHandler<GetProductByIdRequest, ObjectResponse<ProductResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetProductByIdHandler(
        ILogger<GetProductByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ProductResponse>> Handle(GetProductByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ProductResponse> result = new ObjectResponse<ProductResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Product>()
                .Where(d => d.ProductId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ProductResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Product {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Product {request}", request.Id);
            result.Error("Failed Get Detail Product", ex.Message);
        }
        return result;
    }
}

