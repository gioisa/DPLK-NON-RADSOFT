
namespace Radsoft.DPLK.Front.Core.Query;

#region Request
public class GetCountStatusGroupContributionRequest : IRequest<ObjectResponse<Dictionary<string, int>>>
{
    public Guid? GroupParticipantId { get; set; }
}
#endregion

internal class GetCountStatusGroupContributionHandler : IRequestHandler<GetCountStatusGroupContributionRequest, ObjectResponse<Dictionary<string, int>>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetCountStatusGroupContributionHandler(
        ILogger<GetCountStatusGroupContributionHandler> logger,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<Dictionary<string, int>>> Handle(GetCountStatusGroupContributionRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Dictionary<string, int>> result = new();
        try
        {
            List<string> status =
            [
                StatusApproval.Draft.ToString(),
                StatusApproval.ProcessApproval.ToString(),
                StatusApproval.Paid.ToString()
            ];

            var query = _Context.Entity<Data.Model.GroupContribution>()
                .Where(a => status.Contains(a.Status))
                .AsQueryable();

            if (request.GroupParticipantId.HasValue)
                query = query
                    .Where(a => a.GroupParticipantId == request.GroupParticipantId.Value)
                    .AsQueryable();

            result.Data = await query
                .GroupBy(a => a.Status)
                .Select(a => new
                {
                    a.Key,
                    Value = a.Count()
                })
                .AsNoTracking()
                .ToDictionaryAsync(a => a.Key, b => b.Value);

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Count Status");
            result.Error("Failed Get Count Status", ex.Message);
        }
        return result;
    }
}
