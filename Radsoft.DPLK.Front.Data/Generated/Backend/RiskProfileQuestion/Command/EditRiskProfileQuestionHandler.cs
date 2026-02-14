using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditRiskProfileQuestionMapping : Profile
{
    public EditRiskProfileQuestionMapping()
    {
        CreateMap<EditRiskProfileQuestionRequest, RiskProfileQuestionRequest>().ReverseMap();
    }
}

public class EditRiskProfileQuestionRequest : RiskProfileQuestionRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion, EditRiskProfileQuestionRequest>, IRequest<StatusResponse>
{
    [Required]
    public long Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditRiskProfileQuestionRequest, Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditRiskProfileQuestionHandler : IRequestHandler<EditRiskProfileQuestionRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditRiskProfileQuestionHandler(
        ILogger<EditRiskProfileQuestionHandler> logger,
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

    public async Task<StatusResponse> Handle(EditRiskProfileQuestionRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion>()
                .Where(d => d.RiskProfileQuestionId == request.Id)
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
                    result.Error("Error while commit at EditRiskProfileQuestionHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id RiskProfileQuestion {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit RiskProfileQuestion {request}", request);
            result.Error("Failed Edit RiskProfileQuestion", ex.Message);
        }
        return result;
    }
}

