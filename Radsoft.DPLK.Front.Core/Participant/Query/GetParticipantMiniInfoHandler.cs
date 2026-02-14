using Microsoft.EntityFrameworkCore;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetParticipantMiniInfoHandler : IRequestHandler<GetParticipantMiniInfoRequest, ObjectResponse<ParticipantMiniInfoResponse>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantMiniInfoHandler(
        ILogger<GetParticipantMiniInfoHandler> logger,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantMiniInfoResponse>> Handle(GetParticipantMiniInfoRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantMiniInfoResponse> result = new();
        try
        {
            result.Data = await _Context.Entity<Data.Model.Participant>()
                .Where(a => a.CoreParticipantId == request.ParticipantId)
                .AsNoTracking()
                .Select(a => new ParticipantMiniInfoResponse
                {
                    Name = a.Name,
                    IdCardNumber = a.IdCardNumber,
                    DateOfBirth = a.DateOfBirth,
                    DocumentNo = a.DocumentNo,
                    RiskProfileName = _Context.Entity<Data.Model.ParticipantRiskProfile>()
                        .Where(rp => rp.ParticipantId == a.ParticipantId)
                        .Select(rp => rp.ProfileName)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();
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
