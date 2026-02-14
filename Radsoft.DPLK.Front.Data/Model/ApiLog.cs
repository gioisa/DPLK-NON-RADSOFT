using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class ApiLog : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid ApiLogId { get; set; }
    public Guid UserAccountId { get; set; }
    public string EndPoint { get; set; }
    public byte[] Request { get; set; }
    public byte[] Response { get; set; }

    public virtual UserAccount UserAccount { get; set; }
}
