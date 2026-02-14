using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditConfigMapping : Profile
{
    public EditConfigMapping()
    {
        CreateMap<EditConfigRequest, ConfigRequest>().ReverseMap();
    }
}

public class EditConfigRequest : ConfigRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.Config, EditConfigRequest>, IRequest<StatusResponse>
{
    [Required]
    public string Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditConfigRequest, Radsoft.DPLK.Front.Data.Model.Config> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditConfigHandler : IRequestHandler<EditConfigRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditConfigHandler(
        ILogger<EditConfigHandler> logger,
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

    public async Task<StatusResponse> Handle(EditConfigRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Config>()
                .Where(d => d.ConfigId == request.Id)
                .FirstOrDefaultAsync();
            if (existingItems != null)
            {
                var item = _Mapper.Map(request, existingItems);
                item.UpdatedBy = request.UserAccountId.ToString();
                item.UpdatedAt = DateTime.Now;

                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at EditConfigHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id Config {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit Config {request}", request);
            result.Error("Failed Edit Config", ex.Message);
        }
        return result;
    }
}

