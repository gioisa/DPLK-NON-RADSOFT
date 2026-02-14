using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class UserActivity : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid UserActivityId { get; set; }
    public Guid UserAccountId { get; set; }
    public string PagePath { get; set; }

    public virtual UserAccount UserAccount { get; set; }
}
