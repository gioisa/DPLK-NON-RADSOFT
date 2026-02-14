using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class CountBenefitPaymentByParticipantRequest : IRequest<ObjectResponse<int>>
{
    public long ParticipantId { get; set; }
}

internal class CountBenefitPaymentByParticipantHandler : IRequestHandler<CountBenefitPaymentByParticipantRequest, ObjectResponse<int>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public CountBenefitPaymentByParticipantHandler(
        ILogger<CountBenefitPaymentByParticipantHandler> logger,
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

    public async Task<ObjectResponse<int>> Handle(CountBenefitPaymentByParticipantRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<int> result = new ObjectResponse<int>();
        try
        {
            var query = _Context.Entity<Radsoft.DPLK.Front.Data.Model.BenefitPayment>()
                .Where(d => d.CoreParticipantId == request.ParticipantId)
                .AsQueryable();

            result.Data = await query.CountAsync();
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Count BenefitPayment");
            result.Error("Failed Get Count BenefitPayment", ex.Message);
        }
        return result;
    }
}

