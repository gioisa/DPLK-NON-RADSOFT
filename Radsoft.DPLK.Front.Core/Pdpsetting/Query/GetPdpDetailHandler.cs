using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Radsoft.DPLK.Front.Core.Query;

public class GetPdpDetailByOrganizationRequest : IRequest<ObjectResponse<PdpSettingDetailResponse>>
{
    public long OrganizationId { get; set; }
    public DateTime EffectiveDate { get; set; }
}
internal class GetPdpDetailHandler : IRequestHandler<GetPdpDetailByOrganizationRequest, ObjectResponse<PdpSettingDetailResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMapper _Mapper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPdpDetailHandler(
        ILogger<GetPdpDetailHandler> logger,
        IMapper mapper,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mapper = mapper;
        _Context = context;
    }
    public async Task<ObjectResponse<PdpSettingDetailResponse>> Handle(GetPdpDetailByOrganizationRequest request, CancellationToken cancellationToken)
    {
        var result = new ObjectResponse<PdpSettingDetailResponse>();
        try
        {
            var dataPdp = await _Context.Entity<Data.Model.Pdpsetting>()
                                        .Where(d => d.CoreOrganizationId == request.OrganizationId
                                                   && d.EffectiveDate <= request.EffectiveDate.ToDateOnly() &&
                                                   d.Status == StatusApproval.Approved.ToString())
                                        //.Include(p => p.PDP)
                                        .AsNoTracking()
                                        .Join(_Context.Entity<Data.Model.Organization>().AsNoTracking(),
                                         pdp => pdp.CoreOrganizationId,
                                         org => org.CoreOrganizationId,
                                         (pdp, org) => new { pdp, org })
                                        .OrderByDescending(p => p.pdp.EffectiveDate)
                                        .FirstOrDefaultAsync();

            if (dataPdp != null)
            {
                result.Data = _Mapper.Map<PdpSettingDetailResponse>(dataPdp.pdp);
                result.Data.OrganizationName = dataPdp.org.OrganizationName;

                var getEnum = Enum.GetValues(typeof(PDPSettingColumName)).Cast<PDPSettingColumName>().ToList();
                var propertyMap = result.Data.GetType().GetProperties().ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

                foreach (var colum in getEnum)
                {
                    var dataDetail = await _Context.Entity<Data.Model.PdpsettingDetail>().Where(p => p.CorePdpsettingId == dataPdp.pdp.CorePdpsettingId && p.FieldName == colum.ToString()).FirstOrDefaultAsync();

                    if (dataDetail != null && propertyMap.TryGetValue(colum.ToString(), out PropertyInfo property))
                    {
                        if (property.CanWrite)
                        {
                            // Konversi tipe berdasarkan model
                            object value = Convert.ChangeType(dataDetail.Value, property.PropertyType);
                            property.SetValue(result.Data, value);
                        }
                    }
                }

                result.OK();
            }
            else
                result.NotFound($"Organisasi id {request.OrganizationId} pada tanggal {request.EffectiveDate} Tidak Ditemukan");
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Detail Pdpsetting {request}", request.OrganizationId);
            result.Error("Failed Get Detail Pdpsetting", ex.Message);
        }

        return result;
    }
}
