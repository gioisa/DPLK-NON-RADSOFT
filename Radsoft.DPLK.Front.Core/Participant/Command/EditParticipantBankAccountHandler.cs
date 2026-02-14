using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class EditParticipantBankAccountMapping : Profile
{
    public EditParticipantBankAccountMapping()
    {
        CreateMap<EditParticipantBankAccountRequest, ParticipantBankAccountRequest>().ReverseMap();
    }
}

public class EditParticipantBankAccountRequest : ParticipantBankAccountRequest, IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount, EditParticipantBankAccountRequest>, IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
    public void Mapping(IMappingExpression<EditParticipantBankAccountRequest, Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount> map)
    {
        //use this for mapping
        //map.ForMember(d => d.EF_COLUMN, opt => opt.MapFrom(s => s.Object));
    }
}
#endregion

internal class EditParticipantBankAccountHandler : IRequestHandler<EditParticipantBankAccountRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public EditParticipantBankAccountHandler(
        ILogger<EditParticipantBankAccountHandler> logger,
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

    public async Task<StatusResponse> Handle(EditParticipantBankAccountRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var existingItems = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantBankAccount>()
                .Where(d => d.ParticipantBankAccountId == request.Id)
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
                    result.Error("Error while commit at EditParticipantBankAccountHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id ParticipantBankAccount {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Edit ParticipantBankAccount {request}", request);
            result.Error("Failed Edit ParticipantBankAccount", ex.Message);
        }
        return result;
    }
}

