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
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundItemByIdHandler(
        ILogger<GetMappingFundItemByIdHandler> logger,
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
                var fund = await _Context.Entity<Data.Model.Fund>()
                    .Where(a => a.CoreFundId == item.CoreFundId)
                    .Select(a => new
                    {
                        a.Name,
                        a.Description,
                        a.MvFundType,
                        a.MvRiskAppetite,
                        a.MvCurrency
                    })
                    .AsNoTracking()
                    .FirstAsync();

                var mvFundType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.FundType));
                var mvRiskAppetite = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.RiskAppetite));
                var mvCurrency = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Currency));

                result.Data = _Mapper.Map<MappingFundItemResponse>(item);

                result.Data.FundName = fund?.Name;
                result.Data.FundDescription = fund?.Description;
                result.Data.FundType = mvFundType.ToReference(fund?.MvFundType);
                result.Data.FundRisk = mvRiskAppetite.ToReference(fund?.MvRiskAppetite);
                result.Data.FundCurrency = mvCurrency.ToReference(fund?.MvCurrency);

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

