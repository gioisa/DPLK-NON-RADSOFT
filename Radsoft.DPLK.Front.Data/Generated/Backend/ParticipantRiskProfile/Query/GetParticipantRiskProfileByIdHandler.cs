using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantRiskProfileByIdRequest : IRequest<ObjectResponse<ParticipantRiskProfileResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantRiskProfileByIdHandler : IRequestHandler<GetParticipantRiskProfileByIdRequest, ObjectResponse<ParticipantRiskProfileResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantRiskProfileByIdHandler(
        ILogger<GetParticipantRiskProfileByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantRiskProfileResponse>> Handle(GetParticipantRiskProfileByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantRiskProfileResponse> result = new ObjectResponse<ParticipantRiskProfileResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile>()
                .Where(d => d.ParticipantRiskProfileId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantRiskProfileResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ParticipantRiskProfile {request}", request.Id);
            result.Error("Failed Get Detail ParticipantRiskProfile", ex.Message);
        }
        return result;
    }
}

