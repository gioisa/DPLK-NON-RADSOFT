using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditParticipantInvestmentMapping : Profile
{
    public EditParticipantInvestmentMapping()
    {
        CreateMap<EditParticipantInvestmentRequest, ParticipantInvestmentRequest>().ReverseMap();
    }
}

public class EditParticipantInvestmentRequest : ParticipantInvestmentRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, EditParticipantInvestmentRequest>, IRequest<ObjectResponse<Guid>>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditParticipantInvestmentRequest, Radsoft.DPLK.Front.Data.Model.ParticipantInvestment> map)
    {
        //use this for mapping
        map.ForMember(d => d.MvGrossIncome, opt => opt.MapFrom(s => s.GrossIncomeCode))
            .ForMember(d => d.MvInvestmentPurpose, opt => opt.MapFrom(s => s.InvestmentPurposeCode))
            .ForMember(d => d.MvPremiumPaymentFreq, opt => opt.MapFrom(s => s.PremiumPaymentFreqCode))
            .ForMember(d => d.MvSourceOfFund, opt => opt.MapFrom(s => s.SourceOfFundCode));
    }
}
#endregion

internal class EditParticipantInvestmentHandler : IRequestHandler<EditParticipantInvestmentRequest, ObjectResponse<Guid>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditParticipantInvestmentHandler(
        ILogger<EditParticipantInvestmentHandler> logger,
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

    public async Task<ObjectResponse<Guid>> Handle(EditParticipantInvestmentRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment>()
                .Where(d => d.ParticipantInvestmentId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);
                item.UpdatedBy = request.UserAccountId.ToString();
                item.UpdatedAt = DateTime.Now;

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.Data = item.ParticipantInvestmentId;
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditParticipantInvestmentHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id ParticipantInvestment {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit ParticipantInvestment {request}", request);
            result.Error("Failed Edit ParticipantInvestment", ex.Message);
        }
        return result;
    }
}

