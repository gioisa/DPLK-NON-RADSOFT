namespace Radsoft.DPLK.Front.Core.Model;

public class MasterValueRegionDetailQueryResult
{
    public Guid UrbanVillageId { get; set; }
    public long UrbanVillageCoreId { get; set; }
    public string UrbanVillageCode { get; set; }
    public string UrbanVillageValue { get; set; }
    public Guid DistrictId { get; set; }
    public long DistrictCoreId { get; set; }
    public string DistrictCode { get; set; }
    public string DistrictValue { get; set; }
    public Guid MunicipalId { get; set; }
    public long MunicipalCoreId { get; set; }
    public string MunicipalCode { get; set; }
    public string MunicipalValue { get; set; }
    public Guid ProvinceId { get; set; }
    public long ProvinceCoreId { get; set; }
    public string ProvinceCode { get; set; }
    public string ProvinceValue { get; set; }
}

public class MasterValueRegionDetailResponse
{
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel Municipal { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel UrbanVillage { get; set; }
}
