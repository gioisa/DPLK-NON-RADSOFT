using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetCashRefByCoreIdRequest : IRequest<ObjectResponse<CashRefResponse>>
{
    [Required]
    public long CoreId { get; set; }
}

internal class GetCashRefByCoreIdHandler : IRequestHandler<GetCashRefByCoreIdRequest, ObjectResponse<CashRefResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetCashRefByCoreIdHandler(
        ILogger<GetCashRefByCoreIdHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<CashRefResponse>> Handle(GetCashRefByCoreIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<CashRefResponse> result = new ObjectResponse<CashRefResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.CashRef>()
                .Where(d => d.CoreCashRefId == request.CoreId)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<CashRefResponse>(item);

                var mvCurrency = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Currency));

                result.Data.BankName = await _Context.Entity<Data.Model.Bank>()
                    .Where(a => a.CoreBankId == item.CoreBankId)
                    .Select(a => a.Name)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
                
                result.Data.BankBranchName = await _Context.Entity<Data.Model.BankBranch>()
                    .Where(a => a.CoreBankBranchId == item.CoreBankBranchId)
                    .Select(a => a.Name)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                result.OK();
            }
            else
                result.NotFound();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail CashRef");
            result.Error("Failed Get Detail CashRef", ex.Message);
        }
        return result;
    }
}

