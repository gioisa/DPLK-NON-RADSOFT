using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class GroupParticipant : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid GroupParticipantId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public long? CoreProductId { get; set; }
    public long? CoreOrganizationId { get; set; }
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public DateOnly? EstDate { get; set; }
    public string Email { get; set; }
    public string Tin { get; set; }
    public string EstDeedNo { get; set; }
    public DateOnly? EstDeedDate { get; set; }
    public string NotaryName { get; set; }
    public string LicenseNo { get; set; }
    public string MvCompanyAsset { get; set; }
    public string MvTypeOfEntity { get; set; }
    public string TypeOfEntityOther { get; set; }
    public int? ParticipantQty { get; set; }

    public virtual ICollection<GroupContribution> GroupContribution { get; set; } = new List<GroupContribution>();
    public virtual ICollection<GroupContributionPaymentCode> GroupContributionPaymentCode { get; set; } = new List<GroupContributionPaymentCode>();
}
