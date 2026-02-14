using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class OrganizationResponse : IMapResponse<OrganizationResponse, Radsoft.DPLK.Front.Data.Model.Organization>
{
	public Guid OrganizationId { get; set; }
	public long CoreOrganizationId { get; set; }
	public long? CoreOrganizationParentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email { get; set; }
	public DateOnly? EstDate { get; set; }
	public string EstDeedNo { get; set; }
	public int Level { get; set; }
	public string LicenseNo { get; set; }
	public string MvCompanyAsset { get; set; }
	public string MvOrganizationType { get; set; }
	public string MvTypeOfEntity { get; set; }
	public string NotaryName { get; set; }
	public string OrganizationName { get; set; }
	public string Status { get; set; }
	public string TypeOfEntityOther { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Organization, OrganizationResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

