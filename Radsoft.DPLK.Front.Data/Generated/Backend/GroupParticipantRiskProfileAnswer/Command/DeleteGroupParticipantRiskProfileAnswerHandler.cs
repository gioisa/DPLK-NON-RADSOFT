using AutoMapper;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Radsoft.DPLK.Front.Data;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class DeleteGroupParticipantRiskProfileAnswerRequest : IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class DeleteGroupParticipantRiskProfileAnswerHandler : IRequestHandler<DeleteGroupParticipantRiskProfileAnswerRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public DeleteGroupParticipantRiskProfileAnswerHandler(
        ILogger<DeleteGroupParticipantRiskProfileAnswerHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }
    
    public async Task<StatusResponse> Handle(DeleteGroupParticipantRiskProfileAnswerRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer>()
                .Where(d => d.GroupParticipantRiskProfileAnswerId == request.Id)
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
                    result.Error("Error while commit at DeleteGroupParticipantRiskProfileAnswerHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id GroupParticipantRiskProfileAnswer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Delete GroupParticipantRiskProfileAnswer {request}", request.Id);
            result.Error("Failed Delete GroupParticipantRiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

