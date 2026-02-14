using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddChangeLogPropertyMapping : Profile
{
    public AddChangeLogPropertyMapping()
    {
        CreateMap<AddChangeLogPropertyRequest, ChangeLogPropertyRequest>().ReverseMap();
    }
}

public class AddChangeLogPropertyRequest : ChangeLogPropertyRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ChangeLogProperty, AddChangeLogPropertyRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddChangeLogPropertyRequest, Radsoft.DPLK.Front.Data.Model.ChangeLogProperty> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddChangeLogPropertyHandler : IRequestHandler<AddChangeLogPropertyRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddChangeLogPropertyHandler(
        ILogger<AddChangeLogPropertyHandler> logger,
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

    public async Task<StatusResponse> Handle(AddChangeLogPropertyRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.ChangeLogProperty>(request);
            
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddChangeLogPropertyHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add ChangeLogProperty {request}", request);
            result.Error("Failed Add ChangeLogProperty", ex.Message);
        }
        return result;
    }
}

