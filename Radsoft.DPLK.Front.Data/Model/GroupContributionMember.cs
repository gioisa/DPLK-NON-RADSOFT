using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupContributionMember : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupContributionMemberId { get; set; }
    public Guid GroupContributionId { get; set; }
    public Guid GroupParticipantMemberId { get; set; }
    public long? CoreGroupContributionMemberGeneratedId { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? RegistrationFee { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? EmployerNetAmount { get; set; }
    public decimal? NetAmount { get; set; }

    public virtual GroupContribution GroupContribution { get; set; }
    public virtual GroupParticipantMember GroupParticipantMember { get; set; }
}
