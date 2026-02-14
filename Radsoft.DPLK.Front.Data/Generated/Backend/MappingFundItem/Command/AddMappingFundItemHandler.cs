using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddMappingFundItemMapping : Profile
{
    public AddMappingFundItemMapping()
    {
        CreateMap<AddMappingFundItemRequest, MappingFundItemRequest>().ReverseMap();
    }
}

public class AddMappingFundItemRequest : MappingFundItemRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.MappingFundItem, AddMappingFundItemRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddMappingFundItemRequest, Radsoft.DPLK.Front.Data.Model.MappingFundItem> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddMappingFundItemHandler : IRequestHandler<AddMappingFundItemRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddMappingFundItemHandler(
        ILogger<AddMappingFundItemHandler> logger,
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

    public async Task<StatusResponse> Handle(AddMappingFundItemRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.MappingFundItem>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddMappingFundItemHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add MappingFundItem {request}", request);
            result.Error("Failed Add MappingFundItem", ex.Message);
        }
        return result;
    }
}

