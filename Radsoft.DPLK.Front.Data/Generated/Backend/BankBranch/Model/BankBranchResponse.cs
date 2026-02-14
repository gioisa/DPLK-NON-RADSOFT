using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Radsoft.DPLK.Front.Data.Model;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class BankBranchResponse : IMapResponse<BankBranchResponse, Radsoft.DPLK.Front.Data.Model.BankBranch>
{
	public Guid BankBranchId { get; set; }
	public string AddressLine { get; set; }
	public string Attn1 { get; set; }
	public string Attn2 { get; set; }
	public long CoreBankBranchId { get; set; }
	public long CoreBankId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Email1 { get; set; }
	public string Email2 { get; set; }
	public string Fax1 { get; set; }
	public string Fax2 { get; set; }
	public string Name { get; set; }
	public string Phone1 { get; set; }
	public string Phone2 { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.BankBranch, BankBranchResponse> map)
    {
        //use this for mapping
        //map.ForMember(d => d.object, opt => opt.MapFrom(s => s.EF_COLUMN));
    }
}

