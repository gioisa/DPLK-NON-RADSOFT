using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditBenefitPaymentBeneficiaryMapping : Profile
{
    public EditBenefitPaymentBeneficiaryMapping()
    {
        CreateMap<EditBenefitPaymentBeneficiaryRequest, BenefitPaymentBeneficiaryRequest>().ReverseMap();
    }
}

public class EditBenefitPaymentBeneficiaryRequest : BenefitPaymentBeneficiaryRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary, EditBenefitPaymentBeneficiaryRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditBenefitPaymentBeneficiaryRequest, Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary> map)
    {
        //use this for mapping
        map.ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.UpdatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.EmploymentStartDate, opt => opt.MapFrom(s => s.EmploymentStartDate.ToDateOnly()))
            .ForMember(d => d.MvBeneficiaryRelation, opt => opt.MapFrom(s => s.BeneficiaryRelationCode));
    }
}
#endregion

internal class EditBenefitPaymentBeneficiaryHandler : IRequestHandler<EditBenefitPaymentBeneficiaryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditBenefitPaymentBeneficiaryHandler(
        ILogger<EditBenefitPaymentBeneficiaryHandler> logger,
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

    public async Task<StatusResponse> Handle(EditBenefitPaymentBeneficiaryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPaymentBeneficiary>()
                .Where(d => d.BenefitPaymentBeneficiaryId == request.Id)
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
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditBenefitPaymentBeneficiaryHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id BenefitPaymentBeneficiary {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit BenefitPaymentBeneficiary {request}", request);
            result.Error("Failed Edit BenefitPaymentBeneficiary", ex.Message);
        }
        return result;
    }
}

