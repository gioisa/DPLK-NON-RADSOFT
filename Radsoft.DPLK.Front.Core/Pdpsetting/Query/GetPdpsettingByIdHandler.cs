using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPdpsettingByIdRequest : IRequest<ObjectResponse<PdpsettingResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetPdpsettingByIdHandler : IRequestHandler<GetPdpsettingByIdRequest, ObjectResponse<PdpsettingResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPdpsettingByIdHandler(
        ILogger<GetPdpsettingByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<PdpsettingResponse>> Handle(GetPdpsettingByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<PdpsettingResponse> result = new ObjectResponse<PdpsettingResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Pdpsetting>()
                .Where(d => d.PdpsettingId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<PdpsettingResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Pdpsetting {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Pdpsetting {request}", request.Id);
            result.Error("Failed Get Detail Pdpsetting", ex.Message);
        }
        return result;
    }
}

