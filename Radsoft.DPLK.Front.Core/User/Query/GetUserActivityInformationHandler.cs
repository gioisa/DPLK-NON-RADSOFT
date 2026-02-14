
namespace Radsoft.DPLK.Front.Core.Query;

internal class GetUserActivityInformationHandler : IRequestHandler<GetUserActivityInformationRequest, ObjectResponse<GetUserActivityInformationResponse>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetUserActivityInformationHandler(
        ILogger<GetUserActivityInformationHandler> logger,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<GetUserActivityInformationResponse>> Handle(GetUserActivityInformationRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GetUserActivityInformationResponse> result = new();
        try
        {
            var query = _Context.Entity<Data.Model.UserAccount>()
                .Where(a =>
                        a.MapUserAccountParticipant.ParticipantType == request.ParticipantType.ToString() &&
                        a.MapUserAccountParticipant.IsPic == request.IsPic
                    )
                .AsQueryable();

            if (request.ParticipantType == ParticipantType.Individu)
            {
                query = query
                    .Where(a => a.MapUserAccountParticipant.ParticipantId == request.CoreParticipantId)
                    .AsQueryable();
            }
            else if (request.ParticipantType == ParticipantType.Group)
            {
                query = query
                    .Where(a => a.MapUserAccountParticipant.ParticipantMemberId == request.CoreParticipantId)
                    .AsQueryable();
            }

            result.Data = await query
                .Select(a => new GetUserActivityInformationResponse
                {
                    DateJoined = a.CreatedAt,
                    LastLogin = a.UpdatedAt
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get User Activity Information");
            result.Error("Failed Get User Activity Information", ex.Message);
        }
        return result;
    }
}
