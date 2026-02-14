using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupContribution : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupContributionId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public Guid? GroupContributionPaymentCodeId { get; set; }
    public long? CoreGroupContributionGeneratedId { get; set; }
    public DateOnly? ContributionDate { get; set; }
    public DateOnly? PaymentDate { get; set; }
    public long? CoreProductId { get; set; }
    public string MvContributionType { get; set; }
    public long? CoreCashRefId { get; set; }
    public decimal? TotalEmployerGrossAmount { get; set; }
    public decimal? TotalGrossAmount { get; set; }
    public decimal? TotalRegistrationFee { get; set; }
    public string MvContributionFeeType { get; set; }
    public decimal? TotalContributionFeeValue { get; set; }
    public decimal? TotalEmployerNetAmount { get; set; }
    public decimal? TotalNetAmount { get; set; }
    public string Status { get; set; }

    public virtual GroupContributionPaymentCode GroupContributionPaymentCode { get; set; }
    public virtual GroupParticipant GroupParticipant { get; set; }
    public virtual ICollection<GroupContributionMember> GroupContributionMember { get; set; } = new List<GroupContributionMember>();
}
