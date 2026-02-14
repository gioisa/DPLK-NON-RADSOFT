namespace Radsoft.DPLK.Front.Core.Query;

#region Request
public class GetCountStatusGroupContributionPaymentCodeRequest : IRequest<ObjectResponse<Dictionary<string, int>>>
{
    public Guid? GroupParticipantId { get; set; }
}
#endregion

internal class GetCountStatusGroupContributionPaymentCodeHandler : IRequestHandler<GetCountStatusGroupContributionPaymentCodeRequest, ObjectResponse<Dictionary<string, int>>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetCountStatusGroupContributionPaymentCodeHandler(
        ILogger<GetCountStatusGroupContributionPaymentCodeHandler> logger,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<Dictionary<string, int>>> Handle(GetCountStatusGroupContributionPaymentCodeRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<Dictionary<string, int>> result = new();
        try
        {
            List<string> status =
            [
                StatusApproval.Draft.ToString(),
                StatusApproval.Expired.ToString(),
                StatusApproval.Active.ToString()
            ];

            var query = _Context.Entity<Data.Model.GroupContributionPaymentCode>()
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
