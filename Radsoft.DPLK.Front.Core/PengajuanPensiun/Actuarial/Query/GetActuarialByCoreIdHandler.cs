using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetActuarialByCoreIdRequest : IRequest<ObjectResponse<ActuarialResponse>>
{
    [Required]
    public long Id { get; set; }
}

internal class GetActuarialByCoreIdHandler : IRequestHandler<GetActuarialByCoreIdRequest, ObjectResponse<ActuarialResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetActuarialByCoreIdHandler(
        ILogger<GetActuarialByCoreIdHandler> logger,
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

    public async Task<ObjectResponse<ActuarialResponse>> Handle(GetActuarialByCoreIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ActuarialResponse> result = new();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Actuarial>()
                .Where(d => d.CoreActuarialId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                var mvActuarialType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ActuarialType));
                var mvActuarialParticipantType = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.ActuarialParticipantType));

                result.Data = _Mapper.Map<ActuarialResponse>(item);
                result.Data.ActuarialType = mvActuarialType.ToReference(item.MvActuarialType);
                result.Data.ActuarialParticipantType = mvActuarialParticipantType.ToReference(item.MvActuarialParticipantType);

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Actuarial {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Actuarial {request}", request.Id);
            result.Error("Failed Get Detail Actuarial", ex.Message);
        }
        return result;
    }
}

