using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantBeneficiaryByIdRequest : IRequest<ObjectResponse<GroupParticipantBeneficiaryResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantBeneficiaryByIdHandler : IRequestHandler<GetGroupParticipantBeneficiaryByIdRequest, ObjectResponse<GroupParticipantBeneficiaryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantBeneficiaryByIdHandler(
        ILogger<GetGroupParticipantBeneficiaryByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantBeneficiaryResponse>> Handle(GetGroupParticipantBeneficiaryByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantBeneficiaryResponse> result = new ObjectResponse<GroupParticipantBeneficiaryResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantBeneficiary>()
                .Where(d => d.GroupParticipantBeneficiaryId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantBeneficiaryResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantBeneficiary {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantBeneficiary {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantBeneficiary", ex.Message);
        }
        return result;
    }
}

