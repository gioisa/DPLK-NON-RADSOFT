using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditBenefitPaymentMapping : Profile
{
    public EditBenefitPaymentMapping()
    {
        CreateMap<EditBenefitPaymentRequest, BenefitPaymentRequest>().ReverseMap();
    }
}

public class EditBenefitPaymentRequest : BenefitPaymentRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.BenefitPayment, EditBenefitPaymentRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditBenefitPaymentRequest, Radsoft.DPLK.Front.Data.Model.BenefitPayment> map)
    {
        //use this for mapping
        map.ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => DateTime.Now))
            .ForMember(d => d.UpdatedBy, opt => opt.MapFrom(s => s.UserAccountId.ToString()))
            .ForMember(d => d.EffectiveWorkingDate, opt => opt.MapFrom(s => s.EffectiveWorkingDate.ToDateOnly()))
            .ForMember(d => d.FormDate, opt => opt.MapFrom(s => s.FormDate.ToDateOnly()))
            .ForMember(d => d.RetirementDecreeDate, opt => opt.MapFrom(s => s.RetirementDecreeDate.ToDateOnly()))
            .ForMember(d => d.TransactionDate, opt => opt.MapFrom(s => s.TransactionDate.ToDateOnly()))
            .ForMember(d => d.MvActuarialParticipantType, opt => opt.MapFrom(s => s.ActuarialParticipantTypeCode))
            .ForMember(d => d.MvPensionBenefitType, opt => opt.MapFrom(s => s.PensionBenefitTypeCode));
    }
}
#endregion

internal class EditBenefitPaymentHandler : IRequestHandler<EditBenefitPaymentRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditBenefitPaymentHandler(
        ILogger<EditBenefitPaymentHandler> logger,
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

    public async Task<StatusResponse> Handle(EditBenefitPaymentRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPayment>()
                .Where(d => d.BenefitPaymentId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);

                item.UpdatedAt = DateTime.Now;

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditBenefitPaymentHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id BenefitPayment {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit BenefitPayment {request}", request);
            result.Error("Failed Edit BenefitPayment", ex.Message);
        }
        return result;
    }
}

