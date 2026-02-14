using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class UserRegistration : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid UserRegistrationId { get; set; }
    public string ParticipantType { get; set; }
    public string Email { get; set; }
    public string CompanyName { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Status { get; set; }
}
