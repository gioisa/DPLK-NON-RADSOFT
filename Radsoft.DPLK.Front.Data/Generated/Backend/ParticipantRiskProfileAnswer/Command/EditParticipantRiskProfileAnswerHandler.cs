using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditParticipantRiskProfileAnswerMapping : Profile
{
    public EditParticipantRiskProfileAnswerMapping()
    {
        CreateMap<EditParticipantRiskProfileAnswerRequest, ParticipantRiskProfileAnswerRequest>().ReverseMap();
    }
}

public class EditParticipantRiskProfileAnswerRequest : ParticipantRiskProfileAnswerRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer, EditParticipantRiskProfileAnswerRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditParticipantRiskProfileAnswerRequest, Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditParticipantRiskProfileAnswerHandler : IRequestHandler<EditParticipantRiskProfileAnswerRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditParticipantRiskProfileAnswerHandler(
        ILogger<EditParticipantRiskProfileAnswerHandler> logger,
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

    public async Task<StatusResponse> Handle(EditParticipantRiskProfileAnswerRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer>()
                .Where(d => d.ParticipantRiskProfileAnswerId == request.Id)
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
                    result.Error("Error while commit at EditParticipantRiskProfileAnswerHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id ParticipantRiskProfileAnswer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit ParticipantRiskProfileAnswer {request}", request);
            result.Error("Failed Edit ParticipantRiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

