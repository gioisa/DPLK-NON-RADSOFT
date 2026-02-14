using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetInvestmentTransferByIdRequest : IRequest<ObjectResponse<InvestmentTransferResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetInvestmentTransferByIdHandler : IRequestHandler<GetInvestmentTransferByIdRequest, ObjectResponse<InvestmentTransferResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetInvestmentTransferByIdHandler(
        ILogger<GetInvestmentTransferByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<InvestmentTransferResponse>> Handle(GetInvestmentTransferByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<InvestmentTransferResponse> result = new ObjectResponse<InvestmentTransferResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>()
                .Where(d => d.InvestmentTransferId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<InvestmentTransferResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.InvestmentTransfer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail InvestmentTransfer {request}", request.Id);
            result.Error("Failed Get Detail InvestmentTransfer", ex.Message);
        }
        return result;
    }
}

