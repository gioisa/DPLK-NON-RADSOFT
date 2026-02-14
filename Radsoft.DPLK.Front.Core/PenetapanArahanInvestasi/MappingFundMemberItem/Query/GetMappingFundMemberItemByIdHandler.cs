using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetMappingFundMemberItemByIdRequest : IRequest<ObjectResponse<MappingFundMemberItemResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetMappingFundMemberItemByIdHandler : IRequestHandler<GetMappingFundMemberItemByIdRequest, ObjectResponse<MappingFundMemberItemResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetMappingFundMemberItemByIdHandler(
        ILogger<GetMappingFundMemberItemByIdHandler> logger,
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

    public async Task<ObjectResponse<MappingFundMemberItemResponse>> Handle(GetMappingFundMemberItemByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<MappingFundMemberItemResponse> result = new ObjectResponse<MappingFundMemberItemResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem>()
                .Where(d => d.MappingFundMemberItemId == request.Id)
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

                result.Data = _Mapper.Map<MappingFundMemberItemResponse>(item);

                result.Data.FundName = fund?.Name;
                result.Data.FundDescription = fund?.Description;
                result.Data.FundType = mvFundType.ToReference(fund?.MvFundType);
                result.Data.FundRisk = mvRiskAppetite.ToReference(fund?.MvRiskAppetite);
                result.Data.FundCurrency = mvCurrency.ToReference(fund?.MvCurrency);

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.MappingFundMemberItem {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail MappingFundMemberItem {request}", request.Id);
            result.Error("Failed Get Detail MappingFundMemberItem", ex.Message);
        }
        return result;
    }
}

