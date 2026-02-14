using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class MasterValue : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid MasterValueId { get; set; }
    public long CoreMasterValueId { get; set; }
    public string Type { get; set; }
    public string Code { get; set; }
    public int? Ordinal { get; set; }
    public string Description { get; set; }
    public string V1 { get; set; }
    public string V2 { get; set; }
    public string V3 { get; set; }
    public string V4 { get; set; }
    public string V5 { get; set; }
    public long? ParentId { get; set; }
    public bool? IsDeleted { get; set; }
}
