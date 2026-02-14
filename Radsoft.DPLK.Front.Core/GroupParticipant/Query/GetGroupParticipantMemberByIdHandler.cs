using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantMemberByIdRequest : IRequest<ObjectResponse<GroupParticipantMemberResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantMemberByIdHandler : IRequestHandler<GetGroupParticipantMemberByIdRequest, ObjectResponse<GroupParticipantMemberResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberByIdHandler(
        ILogger<GetGroupParticipantMemberByIdHandler> logger,
        IMapper mapper,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantMemberResponse>> Handle(GetGroupParticipantMemberByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantMemberResponse> result = new ObjectResponse<GroupParticipantMemberResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantMember>()
                .Where(d => d.GroupParticipantMemberId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (item != null)
            {
                var groupParticipant = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipant>().Where(d => d.GroupParticipantId == item.GroupParticipantId).FirstOrDefaultAsync();
                var mvGender = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Gender));
                var mvGrade = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Grade));
                var mvPosition = await _Mediator.Send(new GetMasterValueReferenceListRequest(MasterValueType.Position));
                var mvRegion = await _Mediator.Send(new GetMasterValueRegionDetailRequest(item.MvUrbanVillage));

                result.Data = _Mapper.Map<GroupParticipantMemberResponse>(item);
                result.Data.Gender = mvGender.ToReference(item.MvGender);
                result.Data.Grade = mvGrade.ToReference(item.MvGrade);
                result.Data.Position = mvPosition.ToReference(item.MvPosition);
                result.Data.Province = mvRegion.Data.Province;
                result.Data.Municipal = mvRegion.Data.Municipal;
                result.Data.District = mvRegion.Data.District;
                result.Data.UrbanVillage = mvRegion.Data.UrbanVillage;
                result.Data.CoreOrganizationId = groupParticipant.CoreOrganizationId;

                if (item.CoreBankId.HasValue)
                {
                    result.Data.BankName = await _Context.Entity<Data.Model.Bank>()
                        .Where(a => a.CoreBankId == item.CoreBankId)
                        .Select(a => a.Name)
                        .AsNoTracking()
                        .FirstOrDefaultAsync();
                }

                if (item.CoreBankBranchId.HasValue)
                {
                    result.Data.BankBranchName = await _Context.Entity<Data.Model.BankBranch>()
                        .Where(a => a.CoreBankBranchId == item.CoreBankBranchId)
                        .Select(a => a.Name)
                        .AsNoTracking()
                        .FirstOrDefaultAsync();
                }

                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantMember {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantMember {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantMember", ex.Message);
        }
        return result;
    }
}

