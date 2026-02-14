using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantAddressRequest : IMapRequest<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, ParticipantAddressRequest>
{
	public string AddressLine1 { get; set; }
	public string AddressLine2 { get; set; }
	public string AddressLine3 { get; set; }
	public string AddressTypeCode { get; set; }
	public string ProvinceCode { get; set; }
	public string MunicipalCode { get; set; }
	public string DistrictCode { get; set; }
	public string UrbanVillageCode { get; set; }
	public string Phone { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public string ZipCode { get; set; }

    public void Mapping(IMappingExpression<ParticipantAddressRequest, ParticipantAddress> map)
    {
        map.ForMember(d => d.MvAddressType, opt => opt.MapFrom(s => s.AddressTypeCode))
            .ForMember(d => d.MvProvince, opt => opt.MapFrom(s => s.ProvinceCode))
            .ForMember(d => d.MvMunicipal, opt => opt.MapFrom(s => s.MunicipalCode))
            .ForMember(d => d.MvDistrict, opt => opt.MapFrom(s => s.DistrictCode))
            .ForMember(d => d.MvUrbanVillage, opt => opt.MapFrom(s => s.UrbanVillageCode));
    }
}

