using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ParticipantBankAccount : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ParticipantBankAccountId { get; set; }
    public Guid ParticipantId { get; set; }
    public long? CoreParticipantBankAccountId { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreBankId { get; set; }
    public string AccountName { get; set; }
    public string AccountNumber { get; set; }
    public long? CoreBankBranchId { get; set; }
    public bool? IsDeleted { get; set; }
}
