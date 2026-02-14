using Microsoft.AspNetCore.Mvc;


namespace Radsoft.DPLK.Front.API.Controllers;

public class BankController : BaseController<BankController>
{
    [HttpGet(template: "list")]
    public async Task<IActionResult> List(long? coreBankId, string search, int? start, int? length)
    {
        var req = new GetBankListRequest
        {
            CoreBankId = coreBankId,
            Search = search,
            Start = start,
            Length = length
        };
        return Wrapper(await _Mediator.Send(req), req);
    }

    [HttpGet(template: "{coreBankId}/list_branch")]
    public async Task<IActionResult> ListBranch(long coreBankId, long? coreBankBranchId, string search, int? start, int? length)
    {
        var req = new GetBankBranchListRequest
        {
            CoreBankBranchId = coreBankBranchId,
            CoreBankId = coreBankId,
            Search = search,
            Start = start,
            Length = length
        };
        return Wrapper(await _Mediator.Send(req), req);
    }
}
