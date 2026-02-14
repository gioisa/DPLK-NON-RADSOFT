using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRiskProfileScoringByIdRequest : IRequest<ObjectResponse<RiskProfileScoringResponse>>
{
    [Required]
    public long Id { get; set; }
}

internal class GetRiskProfileScoringByIdHandler : IRequestHandler<GetRiskProfileScoringByIdRequest, ObjectResponse<RiskProfileScoringResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRiskProfileScoringByIdHandler(
        ILogger<GetRiskProfileScoringByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<RiskProfileScoringResponse>> Handle(GetRiskProfileScoringByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<RiskProfileScoringResponse> result = new ObjectResponse<RiskProfileScoringResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileScoring>()
                .Where(d => d.RiskProfileScoringId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<RiskProfileScoringResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.RiskProfileScoring {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail RiskProfileScoring {request}", request.Id);
            result.Error("Failed Get Detail RiskProfileScoring", ex.Message);
        }
        return result;
    }
}

