using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditChangeLogPropertyMapping : Profile
{
    public EditChangeLogPropertyMapping()
    {
        CreateMap<EditChangeLogPropertyRequest, ChangeLogPropertyRequest>().ReverseMap();
    }
}

public class EditChangeLogPropertyRequest : ChangeLogPropertyRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ChangeLogProperty, EditChangeLogPropertyRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditChangeLogPropertyRequest, Radsoft.DPLK.Front.Data.Model.ChangeLogProperty> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditChangeLogPropertyHandler : IRequestHandler<EditChangeLogPropertyRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditChangeLogPropertyHandler(
        ILogger<EditChangeLogPropertyHandler> logger,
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

    public async Task<StatusResponse> Handle(EditChangeLogPropertyRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ChangeLogProperty>()
                .Where(d => d.ChangeLogPropertyId == request.Id)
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
                    result.Error("Error while commit at EditChangeLogPropertyHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id ChangeLogProperty {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit ChangeLogProperty {request}", request);
            result.Error("Failed Edit ChangeLogProperty", ex.Message);
        }
        return result;
    }
}

