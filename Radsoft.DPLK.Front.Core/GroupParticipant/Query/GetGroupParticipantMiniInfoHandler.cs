using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetGroupParticipantMiniInfoHandler : IRequestHandler<GetGroupParticipantMiniInfoRequest, ObjectResponse<GroupParticipantMiniInfoResponse>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMiniInfoHandler(
        ILogger<GetGroupParticipantMiniInfoHandler> logger,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantMiniInfoResponse>> Handle(GetGroupParticipantMiniInfoRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantMiniInfoResponse> result = new();
        try
        {
            var groupParticipant = await _Context.Entity<Data.Model.GroupParticipant>()
                .Where(a => a.CoreGroupParticipantId == request.GroupParticipantId)
                .AsNoTracking()
                .Select(a => new {
                    a.Name,
                    RiskProfileName = _Context.Entity<Data.Model.GroupParticipantRiskProfile>()
                        .Where(rp => rp.CoreGroupParticipantId == a.CoreGroupParticipantId)
                        .Select(rp => rp.ProfileName)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            var address = await _Context.Entity<Data.Model.GroupParticipantAddress>()
                .Where(a => a.CoreGroupParticipantId == request.GroupParticipantId && a.MvAddressType == "1")
                .AsNoTracking()
                .Select(a => a.AddressLine1)
                .FirstOrDefaultAsync();
            result.Data = new GroupParticipantMiniInfoResponse
            {
                Name = groupParticipant.Name,
                Address = address,
                RiskProfileName = groupParticipant.RiskProfileName
            };
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Participant Mini Info");
            result.Error("Failed Get Participant Mini Info", ex.Message);
        }
        return result;
    }
}
