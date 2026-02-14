using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantMemberBeneficiaryByIdRequest : IRequest<ObjectResponse<GroupParticipantMemberBeneficiaryResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantMemberBeneficiaryByIdHandler : IRequestHandler<GetGroupParticipantMemberBeneficiaryByIdRequest, ObjectResponse<GroupParticipantMemberBeneficiaryResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberBeneficiaryByIdHandler(
        ILogger<GetGroupParticipantMemberBeneficiaryByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantMemberBeneficiaryResponse>> Handle(GetGroupParticipantMemberBeneficiaryByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantMemberBeneficiaryResponse> result = new ObjectResponse<GroupParticipantMemberBeneficiaryResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary>()
                .Where(d => d.GroupParticipantMemberBeneficiaryId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantMemberBeneficiaryResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantMemberBeneficiary {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantMemberBeneficiary", ex.Message);
        }
        return result;
    }
}

