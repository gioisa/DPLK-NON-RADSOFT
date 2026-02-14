using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionMemberResponse : IMapResponse<GroupContributionMemberResponse, Radsoft.DPLK.Front.Data.Model.GroupContributionMember>
{
	public Guid GroupContributionMemberId { get; set; }
	public decimal? ContributionFeeValue { get; set; }
	public long? CoreGroupContributionMemberGeneratedId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EmployerGrossAmount { get; set; }
	public decimal? EmployerNetAmount { get; set; }
	public decimal? GrossAmount { get; set; }
	public Guid GroupContributionId { get; set; }
	public Guid GroupParticipantMemberId { get; set; }
	public decimal? NetAmount { get; set; }
	public decimal? RegistrationFee { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, GroupContributionMemberResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

