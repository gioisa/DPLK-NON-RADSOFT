using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetFundPositionByIdRequest : IRequest<ObjectResponse<FundPositionResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetFundPositionByIdHandler : IRequestHandler<GetFundPositionByIdRequest, ObjectResponse<FundPositionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetFundPositionByIdHandler(
        ILogger<GetFundPositionByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<FundPositionResponse>> Handle(GetFundPositionByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<FundPositionResponse> result = new ObjectResponse<FundPositionResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.FundPosition>()
                .Where(d => d.FundPositionId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<FundPositionResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.FundPosition {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail FundPosition {request}", request.Id);
            result.Error("Failed Get Detail FundPosition", ex.Message);
        }
        return result;
    }
}

