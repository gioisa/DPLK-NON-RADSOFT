using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class ActuarialController : BaseController<ActuarialController>
{
    [HttpGet(template: "get_core_id/{id}")]
    public async Task<IActionResult> GetByCoreId(long id)
    {
        return Wrapper(await _Mediator.Send(new GetActuarialByCoreIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetActuarialListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
}

