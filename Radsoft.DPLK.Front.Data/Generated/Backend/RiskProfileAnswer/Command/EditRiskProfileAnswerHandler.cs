using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditRiskProfileAnswerMapping : Profile
{
    public EditRiskProfileAnswerMapping()
    {
        CreateMap<EditRiskProfileAnswerRequest, RiskProfileAnswerRequest>().ReverseMap();
    }
}

public class EditRiskProfileAnswerRequest : RiskProfileAnswerRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, EditRiskProfileAnswerRequest>, IRequest<StatusResponse>
{
    [Required]
    public long Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditRiskProfileAnswerRequest, Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditRiskProfileAnswerHandler : IRequestHandler<EditRiskProfileAnswerRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditRiskProfileAnswerHandler(
        ILogger<EditRiskProfileAnswerHandler> logger,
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

    public async Task<StatusResponse> Handle(EditRiskProfileAnswerRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer>()
                .Where(d => d.RiskProfileAnswerId == request.Id)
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
                    result.Error("Error while commit at EditRiskProfileAnswerHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id RiskProfileAnswer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit RiskProfileAnswer {request}", request);
            result.Error("Failed Edit RiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

