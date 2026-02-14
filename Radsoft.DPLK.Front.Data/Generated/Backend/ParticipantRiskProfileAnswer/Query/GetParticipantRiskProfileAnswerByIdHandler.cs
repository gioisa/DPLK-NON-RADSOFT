using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetParticipantRiskProfileAnswerByIdRequest : IRequest<ObjectResponse<ParticipantRiskProfileAnswerResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetParticipantRiskProfileAnswerByIdHandler : IRequestHandler<GetParticipantRiskProfileAnswerByIdRequest, ObjectResponse<ParticipantRiskProfileAnswerResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetParticipantRiskProfileAnswerByIdHandler(
        ILogger<GetParticipantRiskProfileAnswerByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ParticipantRiskProfileAnswerResponse>> Handle(GetParticipantRiskProfileAnswerByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ParticipantRiskProfileAnswerResponse> result = new ObjectResponse<ParticipantRiskProfileAnswerResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer>()
                .Where(d => d.ParticipantRiskProfileAnswerId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ParticipantRiskProfileAnswerResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ParticipantRiskProfileAnswer {request}", request.Id);
            result.Error("Failed Get Detail ParticipantRiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

