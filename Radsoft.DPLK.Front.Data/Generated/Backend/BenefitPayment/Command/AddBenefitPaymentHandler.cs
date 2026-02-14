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

public class AddBenefitPaymentRequest : BenefitPaymentRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.BenefitPayment, AddBenefitPaymentRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddBenefitPaymentRequest, Radsoft.DPLK.Front.Data.Model.BenefitPayment> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddBenefitPaymentHandler : IRequestHandler<AddBenefitPaymentRequest, StatusResponse>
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

    public async Task<StatusResponse> Handle(AddBenefitPaymentRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.BenefitPayment>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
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

