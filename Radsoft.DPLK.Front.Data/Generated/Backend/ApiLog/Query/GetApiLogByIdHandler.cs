using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetApiLogByIdRequest : IRequest<ObjectResponse<ApiLogResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetApiLogByIdHandler : IRequestHandler<GetApiLogByIdRequest, ObjectResponse<ApiLogResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetApiLogByIdHandler(
        ILogger<GetApiLogByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ApiLogResponse>> Handle(GetApiLogByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ApiLogResponse> result = new ObjectResponse<ApiLogResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ApiLog>()
                .Where(d => d.ApiLogId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ApiLogResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ApiLog {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ApiLog {request}", request.Id);
            result.Error("Failed Get Detail ApiLog", ex.Message);
        }
        return result;
    }
}

