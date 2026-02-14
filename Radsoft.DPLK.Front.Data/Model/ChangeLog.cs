using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ChangeLog : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ChangeLogId { get; set; }
    public Guid UserAccountId { get; set; }
    public string Type { get; set; }
    public string TableName { get; set; }
    public string PrimaryKey { get; set; }

    public virtual UserAccount UserAccount { get; set; }
    public virtual ICollection<ChangeLogProperty> ChangeLogProperty { get; set; } = new List<ChangeLogProperty>();
}
