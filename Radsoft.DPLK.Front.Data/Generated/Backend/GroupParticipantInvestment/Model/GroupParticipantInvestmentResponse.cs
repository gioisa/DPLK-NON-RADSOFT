using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantInvestmentResponse : IMapResponse<GroupParticipantInvestmentResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment>
{
	public Guid GroupParticipantInvestmentId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantInvestmentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EmployerPremium { get; set; }
	public Guid GroupParticipantId { get; set; }
	public string MvEmployerPremiumType { get; set; }
	public string MvPremiumPaymentFreq { get; set; }
	public string MvPremiumType { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, GroupParticipantInvestmentResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

