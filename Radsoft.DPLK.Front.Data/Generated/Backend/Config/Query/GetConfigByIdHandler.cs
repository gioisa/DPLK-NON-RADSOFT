using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetConfigByIdRequest : IRequest<ObjectResponse<ConfigResponse>>
{
    [Required]
    public string Id { get; set; }
}

internal class GetConfigByIdHandler : IRequestHandler<GetConfigByIdRequest, ObjectResponse<ConfigResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetConfigByIdHandler(
        ILogger<GetConfigByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<ConfigResponse>> Handle(GetConfigByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<ConfigResponse> result = new ObjectResponse<ConfigResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.Config>()
                .Where(d => d.ConfigId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<ConfigResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.Config {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Config {request}", request.Id);
            result.Error("Failed Get Detail Config", ex.Message);
        }
        return result;
    }
}

