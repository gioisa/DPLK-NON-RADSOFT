using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddGroupParticipantRiskProfileAnswerMapping : Profile
{
    public AddGroupParticipantRiskProfileAnswerMapping()
    {
        CreateMap<AddGroupParticipantRiskProfileAnswerRequest, GroupParticipantRiskProfileAnswerRequest>().ReverseMap();
    }
}

public class AddGroupParticipantRiskProfileAnswerRequest : GroupParticipantRiskProfileAnswerRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer, AddGroupParticipantRiskProfileAnswerRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddGroupParticipantRiskProfileAnswerRequest, Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddGroupParticipantRiskProfileAnswerHandler : IRequestHandler<AddGroupParticipantRiskProfileAnswerRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddGroupParticipantRiskProfileAnswerHandler(
        ILogger<AddGroupParticipantRiskProfileAnswerHandler> logger,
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

    public async Task<StatusResponse> Handle(AddGroupParticipantRiskProfileAnswerRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddGroupParticipantRiskProfileAnswerHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add GroupParticipantRiskProfileAnswer {request}", request);
            result.Error("Failed Add GroupParticipantRiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

