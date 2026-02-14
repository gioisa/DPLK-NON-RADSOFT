namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantAddressResponse: IMapResponse<ParticipantAddressResponse, Radsoft.DPLK.Front.Data.Model.ParticipantAddress>
{
	public Guid Id { get; set; }
	public string AddressLine1 { get; set; }
	public string AddressLine2 { get; set; }
	public string AddressLine3 { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid ParticipantId { get; set; }
	public MasterValueReferenceModel AddressType { get; set; }
	public MasterValueReferenceModel Province { get; set; }
	public MasterValueReferenceModel Municipal { get; set; }
	public MasterValueReferenceModel District { get; set; }
	public MasterValueReferenceModel UrbanVillage { get; set; }
	public long? CoreParticipantAddressId { get; set; }
	public long? CoreParticipantId { get; set; }
	public string Phone { get; set; }
	public string Rt { get; set; }
	public string Rw { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public string ZipCode { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantAddress, ParticipantAddressResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ParticipantAddressId));
    }
}

