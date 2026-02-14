using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPdpsettingDetailByIdRequest : IRequest<ObjectResponse<PdpsettingDetailResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetPdpsettingDetailByIdHandler : IRequestHandler<GetPdpsettingDetailByIdRequest, ObjectResponse<PdpsettingDetailResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPdpsettingDetailByIdHandler(
        ILogger<GetPdpsettingDetailByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<PdpsettingDetailResponse>> Handle(GetPdpsettingDetailByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<PdpsettingDetailResponse> result = new ObjectResponse<PdpsettingDetailResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.PdpsettingDetail>()
                .Where(d => d.PdpsettingDetailId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<PdpsettingDetailResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.PdpsettingDetail {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail PdpsettingDetail {request}", request.Id);
            result.Error("Failed Get Detail PdpsettingDetail", ex.Message);
        }
        return result;
    }
}

