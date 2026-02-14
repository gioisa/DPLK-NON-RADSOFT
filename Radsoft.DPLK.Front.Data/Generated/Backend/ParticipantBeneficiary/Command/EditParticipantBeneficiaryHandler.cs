using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditParticipantBeneficiaryMapping : Profile
{
    public EditParticipantBeneficiaryMapping()
    {
        CreateMap<EditParticipantBeneficiaryRequest, ParticipantBeneficiaryRequest>().ReverseMap();
    }
}

public class EditParticipantBeneficiaryRequest : ParticipantBeneficiaryRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary, EditParticipantBeneficiaryRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditParticipantBeneficiaryRequest, Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditParticipantBeneficiaryHandler : IRequestHandler<EditParticipantBeneficiaryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditParticipantBeneficiaryHandler(
        ILogger<EditParticipantBeneficiaryHandler> logger,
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

    public async Task<StatusResponse> Handle(EditParticipantBeneficiaryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary>()
                .Where(d => d.ParticipantBeneficiaryId == request.Id)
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
                    result.Error("Error while commit at EditParticipantBeneficiaryHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id ParticipantBeneficiary {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit ParticipantBeneficiary {request}", request);
            result.Error("Failed Edit ParticipantBeneficiary", ex.Message);
        }
        return result;
    }
}

