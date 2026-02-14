using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class AddUserRegistrationMapping : Profile
{
    public AddUserRegistrationMapping()
    {
        CreateMap<AddUserRegistrationRequest, UserRegistrationRequest>().ReverseMap();
    }
}

public class AddUserRegistrationRequest : UserRegistrationRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.UserRegistration, AddUserRegistrationRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<AddUserRegistrationRequest, Radsoft.DPLK.Front.Data.Model.UserRegistration> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class AddUserRegistrationHandler : IRequestHandler<AddUserRegistrationRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public AddUserRegistrationHandler(
        ILogger<AddUserRegistrationHandler> logger,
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

    public async Task<StatusResponse> Handle(AddUserRegistrationRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = _Mapper.Map<Radsoft.DPLK.Front.Data.Model.UserRegistration>(request);
            data.CreatedBy = request.UserAccountId.ToString();
            data.CreatedAt = DateTime.Now;
            
            var commit = await _Context.AddSave(data);
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at AddUserRegistrationHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Add UserRegistration {request}", request);
            result.Error("Failed Add UserRegistration", ex.Message);
        }
        return result;
    }
}

