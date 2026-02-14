using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantMemberRiskProfileAnswerResponse : IMapResponse<GroupParticipantMemberRiskProfileAnswerResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer>
{
	public Guid GroupParticipantMemberRiskProfileAnswerId { get; set; }
	public long? CoreGroupParticipantMemberRiskProfileAnswerId { get; set; }
	public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
	public long? CoreRiskProfileAnswerId { get; set; }
	public long? CoreRiskProfileQuestionId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid GroupParticipantMemberRiskProfileId { get; set; }
	public string RiskProfileAnwserText { get; set; }
	public string RiskProfileQuestionText { get; set; }
	public int? Score { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfileAnswer, GroupParticipantMemberRiskProfileAnswerResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

