using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantMemberRiskProfileResponse : IMapResponse<GroupParticipantMemberRiskProfileResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfile>
{
	public Guid GroupParticipantMemberRiskProfileId { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
	public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly Date { get; set; }
	public Guid GroupParticipantMemberId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfile, GroupParticipantMemberRiskProfileResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

