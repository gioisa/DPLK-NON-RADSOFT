using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Command;

internal class DeleteRepositoryHandler : IRequestHandler<DeleteRepositoryRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public DeleteRepositoryHandler(
        ILogger<DeleteRepositoryHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<StatusResponse> Handle(DeleteRepositoryRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var item = await _Context.Entity<Data.Model.Repository>()
                .Where(d => d.RepositoryId == request.Id)
                .FirstOrDefaultAsync();
            if (item != null)
            {
                var delete = await _Context.DeleteSave(item);
                if (delete.Success)
                {
                    _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, delete.log));
                    result.OK();
                }
                else
                    result.BadRequest(delete.Message);

                return result;
            }
            else
                result.NotFound($"Id Media {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Delete Repository");
            result.Error("Failed Delete Repository", ex.Message);
        }
        return result;
    }
}
