using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetChangeLogByIdRequest : IRequest<ObjectResponse<ChangeLogResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetChangeLogByIdHandler : IRequestHandler<GetChangeLogByIdRequest, ObjectResponse<ChangeLogResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetChangeLogByIdHandler(
        ILogger<GetChangeLogByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ChangeLogResponse>> Handle(GetChangeLogByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ChangeLogResponse> result = new ObjectResponse<ChangeLogResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.ChangeLog>()
                .Where(d => d.ChangeLogId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ChangeLogResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.ChangeLog {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail ChangeLog {request}", request.Id);
            result.Error("Failed Get Detail ChangeLog", ex.Message);
        }
        return result;
    }
}

