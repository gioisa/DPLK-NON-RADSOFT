using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddPph21ProgressiveRateMapping : Profile
{
    public AddPph21ProgressiveRateMapping()
    {
        CreateMap<AddPph21ProgressiveRateRequest, Pph21ProgressiveRateRequest>().ReverseMap();
    }
}

public class AddPph21ProgressiveRateRequest : Pph21ProgressiveRateRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, AddPph21ProgressiveRateRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddPph21ProgressiveRateRequest, Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddPph21ProgressiveRateHandler : IRequestHandler<AddPph21ProgressiveRateRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddPph21ProgressiveRateHandler(
        ILogger<AddPph21ProgressiveRateHandler> logger,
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

    public async Task<StatusResponse> Handle(AddPph21ProgressiveRateRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddPph21ProgressiveRateHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add Pph21ProgressiveRate {request}", request);
            result.Error("Failed Add Pph21ProgressiveRate", ex.Message);
        }
        return result;
    }
}

