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
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberByIdHandler(
        ILogger<GetGroupParticipantMemberByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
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
                result.Data = _Mapper.Map<GroupParticipantMemberResponse>(item);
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

