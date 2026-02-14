using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantBeneficiaryByIdRequest : IRequest<ObjectResponse<ParticipantBeneficiaryResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantBeneficiaryByIdHandler : IRequestHandler<GetParticipantBeneficiaryByIdRequest, ObjectResponse<ParticipantBeneficiaryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantBeneficiaryByIdHandler(
        ILogger<GetParticipantBeneficiaryByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantBeneficiaryResponse>> Handle(GetParticipantBeneficiaryByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantBeneficiaryResponse> result = new ObjectResponse<ParticipantBeneficiaryResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary>()
                .Where(d => d.ParticipantBeneficiaryId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantBeneficiaryResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantBeneficiary {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ParticipantBeneficiary {request}", request.Id);
            result.Error("Failed Get Detail ParticipantBeneficiary", ex.Message);
        }
        return result;
    }
}

