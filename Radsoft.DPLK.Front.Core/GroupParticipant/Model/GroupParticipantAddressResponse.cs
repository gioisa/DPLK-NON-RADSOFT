using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantAddressResponse : IMapResponse<GroupParticipantAddressResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantAddress>
{
	public Guid Id { get; set; }
	public string AddressLine1 { get; set; }
	public string AddressLine2 { get; set; }
	public string AddressLine3 { get; set; }
	public long? CoreGroupParticipantAddressId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Fax { get; set; }
	public Guid GroupParticipantId { get; set; }
    public MasterValueReferenceModel AddressType { get; set; }
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel Municipal { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel UrbanVillage { get; set; }
    public string Phone { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantAddress, GroupParticipantAddressResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupParticipantAddressId));
    }
}

