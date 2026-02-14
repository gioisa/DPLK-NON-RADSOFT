using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddContributionHistoryMapping : Profile
{
    public AddContributionHistoryMapping()
    {
        CreateMap<AddContributionHistoryRequest, ContributionHistoryRequest>().ReverseMap();
    }
}

public class AddContributionHistoryRequest : ContributionHistoryRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ContributionHistory, AddContributionHistoryRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddContributionHistoryRequest, Radsoft.DPLK.Front.Data.Model.ContributionHistory> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddContributionHistoryHandler : IRequestHandler<AddContributionHistoryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddContributionHistoryHandler(
        ILogger<AddContributionHistoryHandler> logger,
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

    public async Task<StatusResponse> Handle(AddContributionHistoryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.ContributionHistory>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddContributionHistoryHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add ContributionHistory {request}", request);
            result.Error("Failed Add ContributionHistory", ex.Message);
        }
        return result;
    }
}

