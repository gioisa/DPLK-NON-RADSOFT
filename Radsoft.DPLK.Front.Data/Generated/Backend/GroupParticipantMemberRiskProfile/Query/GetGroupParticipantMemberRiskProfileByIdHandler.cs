using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantMemberRiskProfileByIdRequest : IRequest<ObjectResponse<GroupParticipantMemberRiskProfileResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantMemberRiskProfileByIdHandler : IRequestHandler<GetGroupParticipantMemberRiskProfileByIdRequest, ObjectResponse<GroupParticipantMemberRiskProfileResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberRiskProfileByIdHandler(
        ILogger<GetGroupParticipantMemberRiskProfileByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantMemberRiskProfileResponse>> Handle(GetGroupParticipantMemberRiskProfileByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantMemberRiskProfileResponse> result = new ObjectResponse<GroupParticipantMemberRiskProfileResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfile>()
                .Where(d => d.GroupParticipantMemberRiskProfileId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantMemberRiskProfileResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfile {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantMemberRiskProfile {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantMemberRiskProfile", ex.Message);
        }
        return result;
    }
}

