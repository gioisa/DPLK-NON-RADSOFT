namespace Radsoft.DPLK.Front.Core.Model;

public partial class OrganizationResponse : IMapResponse<OrganizationResponse, Radsoft.DPLK.Front.Data.Model.Organization>
{
	public Guid Id { get; set; }
	public long CoreOrganizationId { get; set; }
	public long? CoreOrganizationParentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public DateOnly? EstDate { get; set; }
	public string EstDeedNo { get; set; }
	public int Level { get; set; }
	public string LicenseNo { get; set; }
	public MasterValueReferenceModel CompanyAsset { get; set; }
	public MasterValueReferenceModel OrganizationType { get; set; }
	public MasterValueReferenceModel TypeOfEntity { get; set; }
	public string TypeOfEntityOther { get; set; }
	public string NotaryName { get; set; }
	public string OrganizationName { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Organization, OrganizationResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.OrganizationId))
        .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

