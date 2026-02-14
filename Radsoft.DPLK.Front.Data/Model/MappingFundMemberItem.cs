using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class MappingFundMemberItem : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid MappingFundMemberItemId { get; set; }
    public Guid MappingFundMemberId { get; set; }
    public long? CoreFundId { get; set; }
    public int? Persentase { get; set; }

    public virtual MappingFundMember MappingFundMember { get; set; }
}
