using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddBenefitPaymentBeneficiaryMapping : Profile
{
    public AddBenefitPaymentBeneficiaryMapping()
    {
        CreateMap<AddBenefitPaymentBeneficiaryRequest, BenefitPaymentBeneficiaryRequest>().ReverseMap();
    }
}

public class AddBenefitPaymentBeneficiaryRequest : BenefitPaymentBeneficiaryRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, AddBenefitPaymentBeneficiaryRequest>, IRequest<ObjectResponse<Guid>>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddBenefitPaymentBeneficiaryRequest, Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary> map)
    {
        //use this for mapping
        map.ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.CreatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.EmploymentStartDate, opt => opt.MapFrom(s => s.EmploymentStartDate.ToDateOnly()))
            .ForMember(d => d.MvBeneficiaryRelation, opt => opt.MapFrom(s => s.BeneficiaryRelationCode));
    }
}
#endregion

internal class AddBenefitPaymentBeneficiaryHandler : IRequestHandler<AddBenefitPaymentBeneficiaryRequest, ObjectResponse<Guid>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddBenefitPaymentBeneficiaryHandler(
        ILogger<AddBenefitPaymentBeneficiaryHandler> logger,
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

    public async Task<ObjectResponse<Guid>> Handle(AddBenefitPaymentBeneficiaryRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Guid> result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary>(request);
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                result.Data = data.BenefitPaymentBeneficiaryId;
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddBenefitPaymentBeneficiaryHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add BenefitPaymentBeneficiary {request}", request);
            result.Error("Failed Add BenefitPaymentBeneficiary", ex.Message);
        }
        return result;
    }
}

