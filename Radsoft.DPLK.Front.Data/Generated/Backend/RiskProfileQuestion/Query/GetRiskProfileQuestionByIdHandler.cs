using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRiskProfileQuestionByIdRequest : IRequest<ObjectResponse<RiskProfileQuestionResponse>>
{
    [Required]
    public long Id { get; set; }
}

internal class GetRiskProfileQuestionByIdHandler : IRequestHandler<GetRiskProfileQuestionByIdRequest, ObjectResponse<RiskProfileQuestionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRiskProfileQuestionByIdHandler(
        ILogger<GetRiskProfileQuestionByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<RiskProfileQuestionResponse>> Handle(GetRiskProfileQuestionByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<RiskProfileQuestionResponse> result = new ObjectResponse<RiskProfileQuestionResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion>()
                .Where(d => d.RiskProfileQuestionId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<RiskProfileQuestionResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.RiskProfileQuestion {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail RiskProfileQuestion {request}", request.Id);
            result.Error("Failed Get Detail RiskProfileQuestion", ex.Message);
        }
        return result;
    }
}

