using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantRiskProfileAnswerResponse : IMapResponse<ParticipantRiskProfileAnswerResponse, Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer>
{
	public Guid ParticipantRiskProfileAnswerId { get; set; }
	public long? CoreParticipantRiskProfileAnswerId { get; set; }
	public long? CoreParticipantRiskProfileId { get; set; }
	public long? CoreRiskProfileAnswerId { get; set; }
	public long? CoreRiskProfileQuestionId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid ParticipantRiskProfileId { get; set; }
	public string RiskProfileAnwserText { get; set; }
	public string RiskProfileQuestionText { get; set; }
	public int? Score { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer, ParticipantRiskProfileAnswerResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

