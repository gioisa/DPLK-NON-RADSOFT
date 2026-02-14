using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditParticipantRiskProfileMapping : Profile
{
    public EditParticipantRiskProfileMapping()
    {
        CreateMap<EditParticipantRiskProfileRequest, ParticipantRiskProfileRequest>().ReverseMap();
    }
}

public class EditParticipantRiskProfileRequest : ParticipantRiskProfileRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, EditParticipantRiskProfileRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditParticipantRiskProfileRequest, Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditParticipantRiskProfileHandler : IRequestHandler<EditParticipantRiskProfileRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditParticipantRiskProfileHandler(
        ILogger<EditParticipantRiskProfileHandler> logger,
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

    public async Task<StatusResponse> Handle(EditParticipantRiskProfileRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile>()
                .Where(d => d.ParticipantRiskProfileId == request.Id)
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
                    result.Error("Error while commit at EditParticipantRiskProfileHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id ParticipantRiskProfile {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit ParticipantRiskProfile {request}", request);
            result.Error("Failed Edit ParticipantRiskProfile", ex.Message);
        }
        return result;
    }
}

