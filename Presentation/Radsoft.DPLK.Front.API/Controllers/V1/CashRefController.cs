using Microsoft.AspNetCore.Mvc;


namespace Radsoft.DPLK.Front.API.Controllers;

public partial class CashRefController : BaseController<CashRefController>
{
    [HttpGet(template: "get_by_core_id/{coreId}")]
    public async Task<IActionResult> GetByCoreId(long coreId)
    {
        return Wrapper(await _Mediator.Send(new GetCashRefByCoreIdRequest { CoreId = coreId }), new { coreId });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetCashRefListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
}
