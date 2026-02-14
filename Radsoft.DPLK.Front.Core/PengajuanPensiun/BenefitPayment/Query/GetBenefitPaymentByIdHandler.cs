using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBenefitPaymentByIdRequest : IRequest<ObjectResponse<BenefitPaymentResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetBenefitPaymentByIdHandler : IRequestHandler<GetBenefitPaymentByIdRequest, ObjectResponse<BenefitPaymentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBenefitPaymentByIdHandler(
        ILogger<GetBenefitPaymentByIdHandler> logger,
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

    public async Task<ObjectResponse<BenefitPaymentResponse>> Handle(GetBenefitPaymentByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<BenefitPaymentResponse> result = new ObjectResponse<BenefitPaymentResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPayment>()
                .Where(d => d.BenefitPaymentId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                var mvActuarialParticipantType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ActuarialParticipantType));
                var mvPensionBenefitType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.PensionBenefitType));

                result.Data = _Mapper.Map<BenefitPaymentResponse>(item);
                result.Data.ActuarialParticipantType = mvActuarialParticipantType.ToReference(item.MvActuarialParticipantType);
                result.Data.PensionBenefitType = mvPensionBenefitType.ToReference(item.MvPensionBenefitType);

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.BenefitPayment {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail BenefitPayment {request}", request.Id);
            result.Error("Failed Get Detail BenefitPayment", ex.Message);
        }
        return result;
    }
}

