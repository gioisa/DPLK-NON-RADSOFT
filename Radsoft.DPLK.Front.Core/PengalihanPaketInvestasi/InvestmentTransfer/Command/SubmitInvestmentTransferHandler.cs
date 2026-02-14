using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Command;

#region Request
public class SubmitInvestmentTransferRequest : IRequest<StatusResponse>
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

internal class SubmitInvestmentTransferHandler : IRequestHandler<SubmitInvestmentTransferRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public SubmitInvestmentTransferHandler(
        ILogger<SubmitInvestmentTransferHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(SubmitInvestmentTransferRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var data = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.InvestmentTransfer>()
                .Where(d => d.InvestmentTransferId == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (data == null)
            {
                result.NotFound($"Id InvestmentTransfer {request.Id} Tidak Ditemukan");
                return result;
            }

            // Update status menjadi Approved
            data.Status = StatusApproval.Approved.ToString();
            data.UpdatedAt = DateTime.Now;
            data.UpdatedBy = request.UserAccountId.ToString();

            _Context.Update(data);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error("Error while commit at SubmitInvestmentTransferHandler", $"Message :: {commit.Message}, Detail :: {commit.ex}");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Submit InvestmentTransfer {request}", request);
            result.Error("Failed Submit InvestmentTransfer", ex.Message);
        }
        return result;
    }
}

