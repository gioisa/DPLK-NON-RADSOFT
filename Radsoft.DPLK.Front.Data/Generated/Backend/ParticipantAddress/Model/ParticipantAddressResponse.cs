using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantAddressResponse : IMapResponse<ParticipantAddressResponse, Radsoft.DPLK.Front.Data.Model.ParticipantAddress>
{
	public Guid ParticipantAddressId { get; set; }
	public string AddressLine1 { get; set; }
	public string AddressLine2 { get; set; }
	public string AddressLine3 { get; set; }
	public long? CoreParticipantAddressId { get; set; }
	public long? CoreParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string MvAddressType { get; set; }
	public string MvDistrict { get; set; }
	public string MvMunicipal { get; set; }
	public string MvProvince { get; set; }
	public string MvUrbanVillage { get; set; }
	public Guid ParticipantId { get; set; }
	public string Phone { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, ParticipantAddressResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

