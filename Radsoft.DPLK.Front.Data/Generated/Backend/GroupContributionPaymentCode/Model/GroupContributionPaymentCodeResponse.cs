using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionPaymentCodeResponse : IMapResponse<GroupContributionPaymentCodeResponse, Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode>
{
	public Guid GroupContributionPaymentCodeId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? EndDate { get; set; }
	public Guid GroupParticipantId { get; set; }
	public string PaymentCode { get; set; }
	public DateOnly? StartDate { get; set; }
	public string Status { get; set; }
	public decimal? TotalGrossAmount { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, GroupContributionPaymentCodeResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

