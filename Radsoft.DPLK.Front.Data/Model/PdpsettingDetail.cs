using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class PdpsettingDetail : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid PdpsettingDetailId { get; set; }
    public Guid PdpsettingId { get; set; }
    public long? CorePdpsettingDetailId { get; set; }
    public long? CorePdpsettingId { get; set; }
    public string FieldName { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public string ValueType { get; set; }
}
