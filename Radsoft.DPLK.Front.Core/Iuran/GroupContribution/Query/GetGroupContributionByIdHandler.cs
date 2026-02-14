using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupContributionByIdRequest : IRequest<ObjectResponse<GroupContributionResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupContributionByIdHandler : IRequestHandler<GetGroupContributionByIdRequest, ObjectResponse<GroupContributionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupContributionByIdHandler(
        ILogger<GetGroupContributionByIdHandler> logger,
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

    public async Task<ObjectResponse<GroupContributionResponse>> Handle(GetGroupContributionByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupContributionResponse> result = new ObjectResponse<GroupContributionResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContribution>()
                .Include(a => a.GroupContributionPaymentCode)
                .Where(d => d.GroupContributionId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                var product = await _Context.Entity<Data.Model.Product>()
                    .Where(a => a.CoreProductId == item.CoreProductId)
                    .Select(a => new
                    {
                        a.Code,
                        a.Name
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                var mvContributionType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ContributionType));
                var mvContributionFeeType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ContributionFeeType));

                result.Data = _Mapper.Map<GroupContributionResponse>(item);
                result.Data.ProductCode = product?.Code;
                result.Data.ProductName = product?.Name;
                result.Data.ContributionType = mvContributionType.ToReference(item.MvContributionType);
                result.Data.ContributionFeeType = mvContributionFeeType.ToReference(item.MvContributionFeeType);

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupContribution {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupContribution {request}", request.Id);
            result.Error("Failed Get Detail GroupContribution", ex.Message);
        }
        return result;
    }
}

