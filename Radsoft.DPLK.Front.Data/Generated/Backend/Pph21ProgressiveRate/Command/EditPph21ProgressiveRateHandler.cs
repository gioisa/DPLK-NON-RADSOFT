using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditPph21ProgressiveRateMapping : Profile
{
    public EditPph21ProgressiveRateMapping()
    {
        CreateMap<EditPph21ProgressiveRateRequest, Pph21ProgressiveRateRequest>().ReverseMap();
    }
}

public class EditPph21ProgressiveRateRequest : Pph21ProgressiveRateRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate, EditPph21ProgressiveRateRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditPph21ProgressiveRateRequest, Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditPph21ProgressiveRateHandler : IRequestHandler<EditPph21ProgressiveRateRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditPph21ProgressiveRateHandler(
        ILogger<EditPph21ProgressiveRateHandler> logger,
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

    public async Task<StatusResponse> Handle(EditPph21ProgressiveRateRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Pph21ProgressiveRate>()
                .Where(d => d.Pph21ProgressiveRateId == request.Id)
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
                    result.Error("Error while commit at EditPph21ProgressiveRateHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id Pph21ProgressiveRate {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit Pph21ProgressiveRate {request}", request);
            result.Error("Failed Edit Pph21ProgressiveRate", ex.Message);
        }
        return result;
    }
}

