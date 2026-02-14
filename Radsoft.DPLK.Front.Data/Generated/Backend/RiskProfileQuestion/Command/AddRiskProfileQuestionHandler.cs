using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddRiskProfileQuestionMapping : Profile
{
    public AddRiskProfileQuestionMapping()
    {
        CreateMap<AddRiskProfileQuestionRequest, RiskProfileQuestionRequest>().ReverseMap();
    }
}

public class AddRiskProfileQuestionRequest : RiskProfileQuestionRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, AddRiskProfileQuestionRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddRiskProfileQuestionRequest, Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddRiskProfileQuestionHandler : IRequestHandler<AddRiskProfileQuestionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddRiskProfileQuestionHandler(
        ILogger<AddRiskProfileQuestionHandler> logger,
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

    public async Task<StatusResponse> Handle(AddRiskProfileQuestionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddRiskProfileQuestionHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add RiskProfileQuestion {request}", request);
            result.Error("Failed Add RiskProfileQuestion", ex.Message);
        }
        return result;
    }
}

