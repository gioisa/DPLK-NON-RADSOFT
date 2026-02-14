using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetRiskProfileAnswerByIdRequest : IRequest<ObjectResponse<RiskProfileAnswerResponse>>
{
    [Required]
    public long Id { get; set; }
}

internal class GetRiskProfileAnswerByIdHandler : IRequestHandler<GetRiskProfileAnswerByIdRequest, ObjectResponse<RiskProfileAnswerResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetRiskProfileAnswerByIdHandler(
        ILogger<GetRiskProfileAnswerByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<RiskProfileAnswerResponse>> Handle(GetRiskProfileAnswerByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<RiskProfileAnswerResponse> result = new ObjectResponse<RiskProfileAnswerResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer>()
                .Where(d => d.RiskProfileAnswerId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<RiskProfileAnswerResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail RiskProfileAnswer {request}", request.Id);
            result.Error("Failed Get Detail RiskProfileAnswer", ex.Message);
        }
        return result;
    }
}

