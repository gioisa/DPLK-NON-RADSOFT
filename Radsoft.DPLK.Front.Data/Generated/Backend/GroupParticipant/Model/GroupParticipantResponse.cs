using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantResponse : IMapResponse<GroupParticipantResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipant>
{
	public Guid GroupParticipantId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string DocumentNo { get; set; }
	public string Email { get; set; }
	public DateOnly? EstDate { get; set; }
	public DateOnly? EstDeedDate { get; set; }
	public string EstDeedNo { get; set; }
	public string LicenseNo { get; set; }
	public string MvCompanyAsset { get; set; }
	public string MvTypeOfEntity { get; set; }
	public string Name { get; set; }
	public string NotaryName { get; set; }
	public int? ParticipantQty { get; set; }
	public string Tin { get; set; }
	public string TypeOfEntityOther { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipant, GroupParticipantResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

