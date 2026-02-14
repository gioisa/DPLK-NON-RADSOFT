using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantMemberRiskProfileAnswerByIdRequest : IRequest<ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantMemberRiskProfileAnswerByIdHandler : IRequestHandler<GetGroupParticipantMemberRiskProfileAnswerByIdRequest, ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantMemberRiskProfileAnswerByIdHandler(
        ILogger<GetGroupParticipantMemberRiskProfileAnswerByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse>> Handle(GetGroupParticipantMemberRiskProfileAnswerByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse> result = new ObjectResponse<GroupParticipantMemberRiskProfileAnswerResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer>()
                .Where(d => d.GroupParticipantMemberRiskProfileAnswerId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantMemberRiskProfileAnswerResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantMemberRiskProfileAnswer {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantMemberRiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

