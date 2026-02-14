using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditGroupContributionMapping : Profile
{
    public EditGroupContributionMapping()
    {
        CreateMap<EditGroupContributionRequest, GroupContributionRequest>().ReverseMap();
    }
}

public class EditGroupContributionRequest : GroupContributionRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.GroupContribution, EditGroupContributionRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditGroupContributionRequest, Radsoft.DPLK.Front.Data.Model.GroupContribution> map)
    {
        //use this for mapping
        map.ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.UpdatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.MvContributionType, opt => opt.MapFrom(s => s.ContributionTypeCode))
            .ForMember(d => d.MvContributionFeeType, opt => opt.MapFrom(s => s.ContributionFeeTypeCode))
            .ForMember(d => d.ContributionDate, opt => opt.MapFrom(s => s.ContributionDate.ToDateOnly()))
            .ForMember(d => d.PaymentDate, opt => opt.MapFrom(s => s.PaymentDate.ToDateOnly()));
    }
}
#endregion

internal class EditGroupContributionHandler : IRequestHandler<EditGroupContributionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditGroupContributionHandler(
        ILogger<EditGroupContributionHandler> logger,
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

    public async Task<StatusResponse> Handle(EditGroupContributionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupContribution>()
                .Where(d => d.GroupContributionId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);

                item.Status = request.IsDraft ? StatusApproval.Draft.ToString() : StatusApproval.ProcessApproval.ToString();

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();

                    if (!request.IsDraft)
                    {
                        _Mediator.Enqueue("Submit Group Contribution to Core", new SubmitToCoreGroupContributionRequest
                        {
                            GroupContributionId = item.GroupContributionId
                        });
                    }
                }
                else
                    result.Error("Error while commit at EditGroupContributionHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id GroupContribution {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit GroupContribution {request}", request);
            result.Error("Failed Edit GroupContribution", ex.Message);
        }
        return result;
    }
}

