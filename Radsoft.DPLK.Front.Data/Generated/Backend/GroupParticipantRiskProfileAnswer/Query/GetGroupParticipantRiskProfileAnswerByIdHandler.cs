using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetGroupParticipantRiskProfileAnswerByIdRequest : IRequest<ObjectResponse<GroupParticipantRiskProfileAnswerResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetGroupParticipantRiskProfileAnswerByIdHandler : IRequestHandler<GetGroupParticipantRiskProfileAnswerByIdRequest, ObjectResponse<GroupParticipantRiskProfileAnswerResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetGroupParticipantRiskProfileAnswerByIdHandler(
        ILogger<GetGroupParticipantRiskProfileAnswerByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<GroupParticipantRiskProfileAnswerResponse>> Handle(GetGroupParticipantRiskProfileAnswerByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<GroupParticipantRiskProfileAnswerResponse> result = new ObjectResponse<GroupParticipantRiskProfileAnswerResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer>()
                .Where(d => d.GroupParticipantRiskProfileAnswerId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<GroupParticipantRiskProfileAnswerResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.GroupParticipantRiskProfileAnswer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail GroupParticipantRiskProfileAnswer {request}", request.Id);
            result.Error("Failed Get Detail GroupParticipantRiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

