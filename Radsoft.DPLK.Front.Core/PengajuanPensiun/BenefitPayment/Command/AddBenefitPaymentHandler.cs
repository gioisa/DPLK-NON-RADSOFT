using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddBenefitPaymentMapping : Profile
{
    public AddBenefitPaymentMapping()
    {
        CreateMap<AddBenefitPaymentRequest, BenefitPaymentRequest>().ReverseMap();
    }
}

public class AddBenefitPaymentRequest : BenefitPaymentRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.BenefitPayment, AddBenefitPaymentRequest>, IRequest<ObjectResponse<Guid>>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddBenefitPaymentRequest, Radsoft.DPLK.Front.Data.Model.BenefitPayment> map)
    {
        //use this for mapping
        map.ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.CreatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.EffectiveWorkingDate, opt => opt.MapFrom(s => s.EffectiveWorkingDate.ToDateOnly()))
            .ForMember(d => d.FormDate, opt => opt.MapFrom(s => s.FormDate.ToDateOnly()))
            .ForMember(d => d.RetirementDecreeDate, opt => opt.MapFrom(s => s.RetirementDecreeDate.ToDateOnly()))
            .ForMember(d => d.TransactionDate, opt => opt.MapFrom(s => s.TransactionDate.ToDateOnly()))
            .ForMember(d => d.MvActuarialParticipantType, opt => opt.MapFrom(s => s.ActuarialParticipantTypeCode))
            .ForMember(d => d.MvPensionBenefitType, opt => opt.MapFrom(s => s.PensionBenefitTypeCode));
    }
}
#endregion

internal class AddBenefitPaymentHandler : IRequestHandler<AddBenefitPaymentRequest, ObjectResponse<Guid>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddBenefitPaymentHandler(
        ILogger<AddBenefitPaymentHandler> logger,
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

    public async Task<ObjectResponse<Guid>> Handle(AddBenefitPaymentRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.BenefitPayment>(request);

            data.Status = StatusApproval.Draft.ToString();

            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.Data = data.BenefitPaymentId;
                result.OK();
            }
            else
                result.Error("Error while commit at AddBenefitPaymentHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add BenefitPayment {request}", request);
            result.Error("Failed Add BenefitPayment", ex.Message);
        }
        return result;
    }
}

