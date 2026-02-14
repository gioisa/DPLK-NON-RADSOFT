using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class UserAccount : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid UserAccountId { get; set; }
    public int Role { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public Guid? Token { get; set; }
    public DateTime? TokenExpired { get; set; }
    public int AccessFailedCount { get; set; }
    public bool Locked { get; set; }
    public bool Active { get; set; }

    public virtual MapUserAccountParticipant MapUserAccountParticipant { get; set; }
    public virtual ICollection<ApiLog> ApiLog { get; set; } = new List<ApiLog>();
    public virtual ICollection<ChangeLog> ChangeLog { get; set; } = new List<ChangeLog>();
    public virtual ICollection<UserActivity> UserActivity { get; set; } = new List<UserActivity>();
    public virtual ICollection<UserPassword> UserPassword { get; set; } = new List<UserPassword>();
}
