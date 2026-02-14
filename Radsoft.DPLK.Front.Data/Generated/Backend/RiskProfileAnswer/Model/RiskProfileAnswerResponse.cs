using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class RiskProfileAnswerResponse : IMapResponse<RiskProfileAnswerResponse, Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer>
{
	public long RiskProfileAnswerId { get; set; }
	public string Answer { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public int? Ordinal { get; set; }
	public long RiskProfileQuestionId { get; set; }
	public int Score { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.RiskProfileAnswer, RiskProfileAnswerResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

