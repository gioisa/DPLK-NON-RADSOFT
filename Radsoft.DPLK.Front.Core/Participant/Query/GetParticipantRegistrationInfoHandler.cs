namespace Radsoft.DPLK.Front.Core.Query;

internal class GetParticipantRegistrationInfoHandler : IRequestHandler<GetParticipantRegistrationInfoRequest, ObjectResponse<GetParticipantRegistrationInfoResponse>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantRegistrationInfoHandler(
        ILogger<GetParticipantRegistrationInfoHandler> logger,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<GetParticipantRegistrationInfoResponse>> Handle(GetParticipantRegistrationInfoRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GetParticipantRegistrationInfoResponse> result = new();
        try
        {
            var data = await _Context.Entity<Data.Model.MapUserAccountParticipant>()
                .Where(a => a.UserAccountId == request.UserAccountId)
                .Select(a => new
                {
                    a.DataParticipantId,
                    a.StatusParticipant
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (data is not null)
                result.Data = new GetParticipantRegistrationInfoResponse
                {
                    ParticipantId = data.DataParticipantId ?? Guid.Empty,
                    StatusParticipant = Enum.Parse<StatusApproval>(data.StatusParticipant)
                };

            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Participant Registration Info");
            result.Error("Failed Get Participant Registration Info", ex.Message);
        }
        return result;
    }
}
