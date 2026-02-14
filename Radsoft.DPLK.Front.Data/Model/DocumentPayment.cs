using System;
using System.Collections.Generic;
using Radsoft.DPLK.Front.Data.UnitOfWork;

namespace Radsoft.DPLK.Front.Data.Model;

public partial class DocumentPayment : IEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string DbUserName { get; set; }
    public string DbUserHost { get; set; }
    public DateTime? DbLastUpdate { get; set; }
    public byte[] Dbts { get; set; }
    public Guid DocumentPaymentId { get; set; }
    public long CoreProductId { get; set; }
    public string MasterValueCode { get; set; }
    public string MasterValueText { get; set; }
    public string Type { get; set; }
    public string Code { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Sort { get; set; }
    public bool IsMandatory { get; set; }
    public long FileMaxSize { get; set; }
    public string FileExtension { get; set; }
    public bool Active { get; set; }
}
