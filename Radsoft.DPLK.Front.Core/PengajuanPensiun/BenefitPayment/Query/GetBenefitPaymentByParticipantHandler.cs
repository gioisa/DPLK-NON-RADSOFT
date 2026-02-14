using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetBenefitPaymentByParticipantRequest : IRequest<ObjectResponse<BenefitPaymentResponse>>
{
    public long ParticipantId { get; set; }
    public string ParticipantType { get; set; }
}

internal class GetBenefitPaymentByParticipantHandler : IRequestHandler<GetBenefitPaymentByParticipantRequest, ObjectResponse<BenefitPaymentResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetBenefitPaymentByParticipantHandler(
        ILogger<GetBenefitPaymentByParticipantHandler> logger,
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

    public async Task<ObjectResponse<BenefitPaymentResponse>> Handle(GetBenefitPaymentByParticipantRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<BenefitPaymentResponse> result = new ObjectResponse<BenefitPaymentResponse>();
        try
        {
            var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPayment>()
                .Where(d => d.CoreParticipantId == request.ParticipantId && d.ParticipantType == request.ParticipantType)
                .OrderByDescending(d => d.CreatedAt)
                .AsQueryable();

            var item = await (
                    from q in query
                    select new
                    {
                        Data = q,
                        IdCardNumber = (
                            q.ParticipantType == ParticipantType.Individu.ToString() ? (
                                from a in _Context.Entity<Data.Model.Participant>()
                                where a.CoreParticipantId == q.CoreParticipantId
                                select a.IdCardNumber
                            ).FirstOrDefault() :
                            q.ParticipantType == ParticipantType.Group.ToString() ? (
                                from a in _Context.Entity<Data.Model.GroupParticipantMember>()
                                where a.CoreGroupParticipantMemberId == q.CoreParticipantId
                                select a.IdCardNumber
                            ).FirstOrDefault() : null
                        )
                    }
                )
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (item != null)
            {
                result.Data = _Mapper.Map<BenefitPaymentResponse>(item.Data);
                //result.Data.IdCardNumber = item.IdCardNumber;

                var mvPensionBenefitType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.PensionBenefitType));
                var mvMartialStatus = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ActuarialParticipantType));

                result.Data.PensionBenefitType = mvPensionBenefitType.ToReference(item.Data.MvPensionBenefitType);
                result.Data.ActuarialParticipantType = mvPensionBenefitType.ToReference(item.Data.MvActuarialParticipantType);

                result.OK();
            }
            else
                result.NotFound($"participant id {request.ParticipantId} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail BenefitPayment");
            result.Error("Failed Get Detail BenefitPayment", ex.Message);
        }
        return result;
    }
}

