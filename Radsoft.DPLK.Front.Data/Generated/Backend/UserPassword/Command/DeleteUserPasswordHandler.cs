using AutoMapper;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Radsoft.DPLK.Front.Data;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class DeleteUserPasswordRequest : IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class DeleteUserPasswordHandler : IRequestHandler<DeleteUserPasswordRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public DeleteUserPasswordHandler(
        ILogger<DeleteUserPasswordHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }
    
    public async Task<StatusResponse> Handle(DeleteUserPasswordRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.UserPassword>()
                .Where(d => d.UserPasswordId == request.Id)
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
                    result.Error("Error while commit at DeleteUserPasswordHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id UserPassword {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Delete UserPassword {request}", request.Id);
            result.Error("Failed Delete UserPassword", ex.Message);
        }
        return result;
    }
}

