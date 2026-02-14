using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPtkpstatusSettingByIdRequest : IRequest<ObjectResponse<PtkpstatusSettingResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetPtkpstatusSettingByIdHandler : IRequestHandler<GetPtkpstatusSettingByIdRequest, ObjectResponse<PtkpstatusSettingResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPtkpstatusSettingByIdHandler(
        ILogger<GetPtkpstatusSettingByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<PtkpstatusSettingResponse>> Handle(GetPtkpstatusSettingByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<PtkpstatusSettingResponse> result = new ObjectResponse<PtkpstatusSettingResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.PtkpstatusSetting>()
                .Where(d => d.PtkpstatusSettingId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<PtkpstatusSettingResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.PtkpstatusSetting {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail PtkpstatusSetting {request}", request.Id);
            result.Error("Failed Get Detail PtkpstatusSetting", ex.Message);
        }
        return result;
    }
}

