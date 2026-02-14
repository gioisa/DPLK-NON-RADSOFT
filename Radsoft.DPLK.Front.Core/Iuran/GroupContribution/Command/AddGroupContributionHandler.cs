using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddGroupContributionMapping : Profile
{
    public AddGroupContributionMapping()
    {
        CreateMap<AddGroupContributionRequest, GroupContributionRequest>().ReverseMap();
    }
}

public class AddGroupContributionRequest : GroupContributionRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.GroupContribution, AddGroupContributionRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddGroupContributionRequest, Radsoft.DPLK.Front.Data.Model.GroupContribution> map)
    {
        //use this for mapping
        map.ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.CreatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.MvContributionType, opt => opt.MapFrom(s => s.ContributionTypeCode))
            .ForMember(d => d.MvContributionFeeType, opt => opt.MapFrom(s => s.ContributionFeeTypeCode))
            .ForMember(d => d.ContributionDate, opt => opt.MapFrom(s => s.ContributionDate.ToDateOnly()))
            .ForMember(d => d.PaymentDate, opt => opt.MapFrom(s => s.PaymentDate.ToDateOnly()));
    }
}
#endregion

internal class AddGroupContributionHandler : IRequestHandler<AddGroupContributionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddGroupContributionHandler(
        ILogger<AddGroupContributionHandler> logger,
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

    public async Task<StatusResponse> Handle(AddGroupContributionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.GroupContribution>(request);
            data.Status = request.IsDraft ? StatusApproval.Draft.ToString() : StatusApproval.ProcessApproval.ToString();
            data.TotalEmployerGrossAmount = request.Members.Sum(a => a.EmployerGrossAmount);
            data.TotalGrossAmount = request.Members.Sum(a => a.GrossAmount);
            data.TotalContributionFeeValue = request.Members.Sum(a => a.ContributionFeeValue);
            data.TotalRegistrationFee = request.Members.Sum(a => a.RegistrationFee);
            data.TotalEmployerNetAmount = request.Members.Sum(a => a.EmployerNetAmount);
            data.TotalNetAmount = request.Members.Sum(a => a.NetAmount);

            data.GroupContributionMember = [.. request.Members.Select(a => new Data.Model.GroupContributionMember
            {
                CreatedAt = data.CreatedAt,
                CreatedBy = data.CreatedBy,
                GroupParticipantMemberId = a.GroupParticipantMemberId,
                EmployerGrossAmount = a.EmployerGrossAmount,
                GrossAmount = a.GrossAmount,
                ContributionFeeValue = a.ContributionFeeValue,
                RegistrationFee = a.RegistrationFee,
                EmployerNetAmount = a.EmployerNetAmount,
                NetAmount = a.NetAmount
            })];

            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();

                if (!request.IsDraft)
                {
                    _Mediator.Enqueue("Submit Group Contribution to Core", new SubmitToCoreGroupContributionRequest
                    {
                        GroupContributionId = data.GroupContributionId
                    });
                }
            }
            else
                result.Error("Error while commit at AddGroupContributionHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add GroupContribution {request}", request);
            result.Error("Failed Add GroupContribution", ex.Message);
        }
        return result;
    }
}

