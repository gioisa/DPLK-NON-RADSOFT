using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditRepositoryMapping : Profile
{
    public EditRepositoryMapping()
    {
        CreateMap<EditRepositoryRequest, RepositoryRequest>().ReverseMap();
    }
}

public class EditRepositoryRequest : RepositoryRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.Repository, EditRepositoryRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditRepositoryRequest, Radsoft.DPLK.Front.Data.Model.Repository> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditRepositoryHandler : IRequestHandler<EditRepositoryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditRepositoryHandler(
        ILogger<EditRepositoryHandler> logger,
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

    public async Task<StatusResponse> Handle(EditRepositoryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Repository>()
                .Where(d => d.RepositoryId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);
                
                

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditRepositoryHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id Repository {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit Repository {request}", request);
            result.Error("Failed Edit Repository", ex.Message);
        }
        return result;
    }
}

