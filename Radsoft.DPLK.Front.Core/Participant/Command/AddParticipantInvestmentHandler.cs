using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddParticipantInvestmentMapping : Profile
{
    public AddParticipantInvestmentMapping()
    {
        CreateMap<AddParticipantInvestmentRequest, ParticipantInvestmentRequest>().ReverseMap();
    }
}

public class AddParticipantInvestmentRequest : ParticipantInvestmentRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, AddParticipantInvestmentRequest>, IRequest<ObjectResponse<Guid>>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddParticipantInvestmentRequest, Radsoft.DPLK.Front.Data.Model.ParticipantInvestment> map)
    {
        //use this for mapping
        map.ForMember(d => d.MvGrossIncome, opt => opt.MapFrom(s => s.GrossIncomeCode))
            .ForMember(d => d.MvInvestmentPurpose, opt => opt.MapFrom(s => s.InvestmentPurposeCode))
            .ForMember(d => d.MvPremiumPaymentFreq, opt => opt.MapFrom(s => s.PremiumPaymentFreqCode))
            .ForMember(d => d.MvSourceOfFund, opt => opt.MapFrom(s => s.SourceOfFundCode));
    }
}
#endregion

internal class AddParticipantInvestmentHandler : IRequestHandler<AddParticipantInvestmentRequest, ObjectResponse<Guid>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddParticipantInvestmentHandler(
        ILogger<AddParticipantInvestmentHandler> logger,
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

    public async Task<ObjectResponse<Guid>> Handle(AddParticipantInvestmentRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.Data = data.ParticipantInvestmentId;
                result.OK();
            }
            else
                result.Error("Error while commit at AddParticipantInvestmentHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add ParticipantInvestment {request}", request);
            result.Error("Failed Add ParticipantInvestment", ex.Message);
        }
        return result;
    }
}

