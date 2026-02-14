using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupContributionPaymentCode : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupContributionPaymentCodeId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public string PaymentCode { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal? TotalGrossAmount { get; set; }
    public string Status { get; set; }

    public virtual GroupParticipant GroupParticipant { get; set; }
    public virtual ICollection<GroupContribution> GroupContribution { get; set; } = new List<GroupContribution>();
}
