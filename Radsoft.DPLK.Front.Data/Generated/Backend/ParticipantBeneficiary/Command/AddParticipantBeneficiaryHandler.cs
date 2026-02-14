using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddParticipantBeneficiaryMapping : Profile
{
    public AddParticipantBeneficiaryMapping()
    {
        CreateMap<AddParticipantBeneficiaryRequest, ParticipantBeneficiaryRequest>().ReverseMap();
    }
}

public class AddParticipantBeneficiaryRequest : ParticipantBeneficiaryRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary, AddParticipantBeneficiaryRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddParticipantBeneficiaryRequest, Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddParticipantBeneficiaryHandler : IRequestHandler<AddParticipantBeneficiaryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddParticipantBeneficiaryHandler(
        ILogger<AddParticipantBeneficiaryHandler> logger,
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

    public async Task<StatusResponse> Handle(AddParticipantBeneficiaryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddParticipantBeneficiaryHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add ParticipantBeneficiary {request}", request);
            result.Error("Failed Add ParticipantBeneficiary", ex.Message);
        }
        return result;
    }
}

