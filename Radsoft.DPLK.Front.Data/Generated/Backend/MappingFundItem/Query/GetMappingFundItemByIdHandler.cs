using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundItemByIdRequest : IRequest<ObjectResponse<MappingFundItemResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetMappingFundItemByIdHandler : IRequestHandler<GetMappingFundItemByIdRequest, ObjectResponse<MappingFundItemResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundItemByIdHandler(
        ILogger<GetMappingFundItemByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<MappingFundItemResponse>> Handle(GetMappingFundItemByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MappingFundItemResponse> result = new ObjectResponse<MappingFundItemResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundItem>()
                .Where(d => d.MappingFundItemId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<MappingFundItemResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.MappingFundItem {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail MappingFundItem {request}", request.Id);
            result.Error("Failed Get Detail MappingFundItem", ex.Message);
        }
        return result;
    }
}

