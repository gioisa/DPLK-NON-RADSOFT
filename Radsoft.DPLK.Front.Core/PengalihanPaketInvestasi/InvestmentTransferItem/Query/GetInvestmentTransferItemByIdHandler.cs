using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetInvestmentTransferItemByIdRequest : IRequest<ObjectResponse<InvestmentTransferItemResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetInvestmentTransferItemByIdHandler : IRequestHandler<GetInvestmentTransferItemByIdRequest, ObjectResponse<InvestmentTransferItemResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetInvestmentTransferItemByIdHandler(
        ILogger<GetInvestmentTransferItemByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<InvestmentTransferItemResponse>> Handle(GetInvestmentTransferItemByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<InvestmentTransferItemResponse> result = new ObjectResponse<InvestmentTransferItemResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem>()
                .Where(d => d.InvestmentTransferItemId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<InvestmentTransferItemResponse>(item);

                if (item.CoreFundId.HasValue)
                {
                    var objFund = await _Context.Entity<Data.Model.Fund>()
                        .Where(a => a.CoreFundId == item.CoreFundId)
                        .Select(a => new
                        {
                            a.FundCode,
                            a.Name
                        })
                        .AsNoTracking()
                        .FirstOrDefaultAsync();

                    result.Data.FundCode = objFund?.FundCode;
                    result.Data.FundName = objFund?.Name;
                }

                if (item.CoreFundToId.HasValue)
                {
                    var objFundTo = await _Context.Entity<Data.Model.Fund>()
                        .Where(a => a.CoreFundId == item.CoreFundToId)
                        .Select(a => new
                        {
                            a.FundCode,
                            a.Name
                        })
                        .AsNoTracking()
                        .FirstOrDefaultAsync();

                    result.Data.FundToCode = objFundTo?.FundCode;
                    result.Data.FundToName = objFundTo?.Name;
                }

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.InvestmentTransferItem {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail InvestmentTransferItem {request}", request.Id);
            result.Error("Failed Get Detail InvestmentTransferItem", ex.Message);
        }
        return result;
    }
}

