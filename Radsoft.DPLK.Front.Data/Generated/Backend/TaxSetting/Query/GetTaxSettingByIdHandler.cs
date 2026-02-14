using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetTaxSettingByIdRequest : IRequest<ObjectResponse<TaxSettingResponse>>
{
    [Required]
    public Guid Id { get; set; }
}

internal class GetTaxSettingByIdHandler : IRequestHandler<GetTaxSettingByIdRequest, ObjectResponse<TaxSettingResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetTaxSettingByIdHandler(
        ILogger<GetTaxSettingByIdHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }

    public async Task<ObjectResponse<TaxSettingResponse>> Handle(GetTaxSettingByIdRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<TaxSettingResponse> result = new ObjectResponse<TaxSettingResponse>();
        try
        {
            var item = await _Context.Entity<Radsoft.DPLK.Front.Data.Model.TaxSetting>()
                .Where(d => d.TaxSettingId == request.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            if (item != null)
            {
                result.Data = _Mapper.Map<TaxSettingResponse>(item);
                result.OK();
            }
            else
                result.NotFound($"Id Radsoft.DPLK.Front.Data.Model.TaxSetting {request.Id} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail TaxSetting {request}", request.Id);
            result.Error("Failed Get Detail TaxSetting", ex.Message);
        }
        return result;
    }
}

