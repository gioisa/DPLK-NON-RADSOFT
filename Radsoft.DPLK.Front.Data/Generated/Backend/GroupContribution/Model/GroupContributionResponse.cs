using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionResponse : IMapResponse<GroupContributionResponse, Radsoft.DPLK.Front.Data.Model.GroupContribution>
{
	public Guid GroupContributionId { get; set; }
	public DateOnly? ContributionDate { get; set; }
	public long? CoreCashRefId { get; set; }
	public long? CoreGroupContributionGeneratedId { get; set; }
	public long? CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid? GroupContributionPaymentCodeId { get; set; }
	public Guid GroupParticipantId { get; set; }
	public string MvContributionFeeType { get; set; }
	public string MvContributionType { get; set; }
	public DateOnly? PaymentDate { get; set; }
	public string Status { get; set; }
	public decimal? TotalContributionFeeValue { get; set; }
	public decimal? TotalEmployerGrossAmount { get; set; }
	public decimal? TotalEmployerNetAmount { get; set; }
	public decimal? TotalGrossAmount { get; set; }
	public decimal? TotalNetAmount { get; set; }
	public decimal? TotalRegistrationFee { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupContribution, GroupContributionResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

