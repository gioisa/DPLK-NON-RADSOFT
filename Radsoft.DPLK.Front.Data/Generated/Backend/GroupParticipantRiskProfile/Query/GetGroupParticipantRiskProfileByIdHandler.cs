using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantRiskProfileByIdRequest : IRequest<ObjectResponse<GroupParticipantRiskProfileResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantRiskProfileByIdHandler : IRequestHandler<GetGroupParticipantRiskProfileByIdRequest, ObjectResponse<GroupParticipantRiskProfileResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantRiskProfileByIdHandler(
        ILogger<GetGroupParticipantRiskProfileByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantRiskProfileResponse>> Handle(GetGroupParticipantRiskProfileByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantRiskProfileResponse> result = new ObjectResponse<GroupParticipantRiskProfileResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile>()
                .Where(d => d.GroupParticipantRiskProfileId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantRiskProfileResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfile {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantRiskProfile {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantRiskProfile", ex.Message);
        }
        return result;
    }
}

