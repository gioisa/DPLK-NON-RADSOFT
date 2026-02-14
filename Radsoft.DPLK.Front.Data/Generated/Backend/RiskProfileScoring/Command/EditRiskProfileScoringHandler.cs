using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditRiskProfileScoringMapping : Profile
{
    public EditRiskProfileScoringMapping()
    {
        CreateMap<EditRiskProfileScoringRequest, RiskProfileScoringRequest>().ReverseMap();
    }
}

public class EditRiskProfileScoringRequest : RiskProfileScoringRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring, EditRiskProfileScoringRequest>, IRequest<StatusResponse>
{
    [Required]
    public long Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditRiskProfileScoringRequest, Radsoft.DPLK.Front.Data.Model.RiskProfileScoring> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditRiskProfileScoringHandler : IRequestHandler<EditRiskProfileScoringRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditRiskProfileScoringHandler(
        ILogger<EditRiskProfileScoringHandler> logger,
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

    public async Task<StatusResponse> Handle(EditRiskProfileScoringRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring>()
                .Where(d => d.RiskProfileScoringId == request.Id)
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
                    result.Error("Error while commit at EditRiskProfileScoringHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id RiskProfileScoring {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit RiskProfileScoring {request}", request);
            result.Error("Failed Edit RiskProfileScoring", ex.Message);
        }
        return result;
    }
}

