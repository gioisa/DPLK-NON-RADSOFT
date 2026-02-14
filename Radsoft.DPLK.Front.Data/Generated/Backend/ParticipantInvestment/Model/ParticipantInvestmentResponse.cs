using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantInvestmentResponse : IMapResponse<ParticipantInvestmentResponse, Radsoft.DPLK.Front.Data.Model.ParticipantInvestment>
{
	public Guid ParticipantInvestmentId { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreParticipantInvestmentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string InvestmentPurposeOther { get; set; }
	public string MvGrossIncome { get; set; }
	public string MvInvestmentPurpose { get; set; }
	public string MvPremiumPaymentFreq { get; set; }
	public string MvSourceOfFund { get; set; }
	public Guid ParticipantId { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public string SourceOfFundOther { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, ParticipantInvestmentResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

