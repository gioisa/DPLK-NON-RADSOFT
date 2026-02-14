using AutoMapper;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Radsoft.DPLK.Front.Data;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class DeleteParticipantBeneficiaryRequest : IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class DeleteParticipantBeneficiaryHandler : IRequestHandler<DeleteParticipantBeneficiaryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public DeleteParticipantBeneficiaryHandler(
        ILogger<DeleteParticipantBeneficiaryHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }
    
    public async Task<StatusResponse> Handle(DeleteParticipantBeneficiaryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary>()
                .Where(d => d.ParticipantBeneficiaryId == request.Id)
                .FirstOrDefaultAsync();
            if (item != null)
            {
                var commit = await _Context.DeleteSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at DeleteParticipantBeneficiaryHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id ParticipantBeneficiary {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Delete ParticipantBeneficiary {request}", request.Id);
            result.Error("Failed Delete ParticipantBeneficiary", ex.Message);
        }
        return result;
    }
}

