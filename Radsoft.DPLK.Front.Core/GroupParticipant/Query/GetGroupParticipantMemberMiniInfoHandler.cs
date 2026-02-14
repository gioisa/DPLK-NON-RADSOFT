using Microsoft.EntityFrameworkCore;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetGroupParticipantMemberMiniInfoHandler : IRequestHandler<GetGroupParticipantMemberMiniInfoRequest, ObjectResponse<GroupParticipantMemberMiniInfoResponse>>
{
    private readonly ILogger _Logger;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberMiniInfoHandler(
        ILogger<GetGroupParticipantMemberMiniInfoHandler> logger,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantMemberMiniInfoResponse>> Handle(GetGroupParticipantMemberMiniInfoRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantMemberMiniInfoResponse> result = new();
        try
        {

            var member = await _Context.Entity<Data.Model.GroupParticipantMember>()
                .Where(a => a.CoreGroupParticipantId == request.GroupParticipantId && a.CoreGroupParticipantMemberId == request.GroupParticipantMemberId)
                .AsNoTracking()
                .Select(a => new
                {
                    a.DocumentNo,
                    a.Name,
                    a.DateOfBirth,
                    a.Nip
                })
                .FirstOrDefaultAsync();

            var groupParticipant = await _Context.Entity<Data.Model.GroupParticipant>()
                .Where(a => a.CoreGroupParticipantId == request.GroupParticipantId)
                .AsNoTracking()
                .Select(a => a.Name)
                .FirstOrDefaultAsync();

            var address = await _Context.Entity<Data.Model.GroupParticipantAddress>()
                .Where(a => a.CoreGroupParticipantId == request.GroupParticipantId && a.MvAddressType == "1")
                .AsNoTracking()
                .Select(a => a.AddressLine1)
                .FirstOrDefaultAsync();

            result.Data = new GroupParticipantMemberMiniInfoResponse
            {
                Name = member?.Name ?? null,
                Nip = member?.Nip ?? null,
                DateOfBirth = member?.DateOfBirth ?? null,
                DocumentNo = member?.DocumentNo ?? null,
                CompanyName = groupParticipant,
                CompanyAddress = address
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
