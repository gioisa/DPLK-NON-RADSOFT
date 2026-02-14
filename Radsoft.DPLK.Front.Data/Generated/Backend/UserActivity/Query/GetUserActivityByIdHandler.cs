using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetUserActivityByIdRequest : IRequest<ObjectResponse<UserActivityResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetUserActivityByIdHandler : IRequestHandler<GetUserActivityByIdRequest, ObjectResponse<UserActivityResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetUserActivityByIdHandler(
        ILogger<GetUserActivityByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<UserActivityResponse>> Handle(GetUserActivityByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<UserActivityResponse> result = new ObjectResponse<UserActivityResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.UserActivity>()
                .Where(d => d.UserActivityId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<UserActivityResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.UserActivity {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail UserActivity {request}", request.Id);
            result.Error("Failed Get Detail UserActivity", ex.Message);
        }
        return result;
    }
}

