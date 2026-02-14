using AutoMapper;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Radsoft.DPLK.Front.Data;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class ActiveDocumentPaymentRequest : IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public bool Active { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class ActiveDocumentPaymentHandler : IRequestHandler<ActiveDocumentPaymentRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public ActiveDocumentPaymentHandler(
        ILogger<ActiveDocumentPaymentHandler> logger,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(ActiveDocumentPaymentRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new StatusResponse();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.DocumentPayment>()
                .Where(d => d.DocumentPaymentId == request.Id)
                .FirstOrDefaultAsync();
            if (item != null)
            {
                item.Active = request.Active;
                item.UpdatedBy = request.UserAccountId;
                item.UpdatedAt = DateTime.Now;
                
                var commit = await _Context.UpdateSave(item);
                if (commit.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                    result.OK();
                }
                else
                    result.Error("Error while commit at ActiveDocumentPaymentHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
            }
            else
                result.NotFound($"Id DocumentPayment {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Active DocumentPayment {request}", request);
            result.Error("Failed Active DocumentPayment", ex.Message);
        }
        return result;
    }
}

