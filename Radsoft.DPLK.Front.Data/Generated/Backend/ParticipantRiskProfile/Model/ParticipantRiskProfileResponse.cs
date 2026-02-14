using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantRiskProfileResponse : IMapResponse<ParticipantRiskProfileResponse, Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile>
{
	public Guid ParticipantRiskProfileId { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreParticipantRiskProfileId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly Date { get; set; }
	public Guid ParticipantId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, ParticipantRiskProfileResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

