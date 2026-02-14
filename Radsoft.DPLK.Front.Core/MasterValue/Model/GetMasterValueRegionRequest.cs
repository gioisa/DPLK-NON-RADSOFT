namespace Radsoft.DPLK.Front.Core.Model;

public class GetMasterValueRegionDetailRequest : IRequest<ObjectResponse<MasterValueRegionDetailResponse>>
{
    public string UrbanVillageCode { get; set; }

    public GetMasterValueRegionDetailRequest()
    {

    }

    public GetMasterValueRegionDetailRequest(string urbanVillageCode)
    {
        UrbanVillageCode = urbanVillageCode;
    }
}
