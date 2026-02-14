using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetCashRefByIdRequest : IRequest<ObjectResponse<CashRefResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetCashRefByIdHandler : IRequestHandler<GetCashRefByIdRequest, ObjectResponse<CashRefResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetCashRefByIdHandler(
        ILogger<GetCashRefByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<CashRefResponse>> Handle(GetCashRefByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<CashRefResponse> result = new ObjectResponse<CashRefResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.CashRef>()
                .Where(d => d.CashRefId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<CashRefResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.CashRef {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail CashRef {request}", request.Id);
            result.Error("Failed Get Detail CashRef", ex.Message);
        }
        return result;
    }
}

