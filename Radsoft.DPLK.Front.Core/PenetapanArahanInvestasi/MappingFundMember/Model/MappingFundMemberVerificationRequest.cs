using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Radsoft.DPLK.Front.Core.PenetapanArahanInvestasi.MappingFundMember.Model;
public partial class MappingFundMemberVerificationRequest
{
    public Guid MappingFundMemberId { get; set; }
    public StatusApproval Status { get; set; }
}
