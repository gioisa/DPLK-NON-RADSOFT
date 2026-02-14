using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetFundByIdRequest : IRequest<ObjectResponse<FundResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetFundByIdHandler : IRequestHandler<GetFundByIdRequest, ObjectResponse<FundResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetFundByIdHandler(
        ILogger<GetFundByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<FundResponse>> Handle(GetFundByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<FundResponse> result = new ObjectResponse<FundResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Fund>()
                .Where(d => d.FundId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<FundResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Fund {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Fund {request}", request.Id);
            result.Error("Failed Get Detail Fund", ex.Message);
        }
        return result;
    }
}

