using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPph21ProgressiveRateByIdRequest : IRequest<ObjectResponse<Pph21ProgressiveRateResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetPph21ProgressiveRateByIdHandler : IRequestHandler<GetPph21ProgressiveRateByIdRequest, ObjectResponse<Pph21ProgressiveRateResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPph21ProgressiveRateByIdHandler(
        ILogger<GetPph21ProgressiveRateByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<Pph21ProgressiveRateResponse>> Handle(GetPph21ProgressiveRateByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Pph21ProgressiveRateResponse> result = new ObjectResponse<Pph21ProgressiveRateResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate>()
                .Where(d => d.Pph21ProgressiveRateId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<Pph21ProgressiveRateResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Pph21ProgressiveRate {request}", request.Id);
            result.Error("Failed Get Detail Pph21ProgressiveRate", ex.Message);
        }
        return result;
    }
}

