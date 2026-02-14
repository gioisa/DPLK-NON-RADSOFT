using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public class LogController : BaseController<LogController>
{
    [HttpPost(template: "api_list")]
    public async Task<IActionResult> ApiList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetApiLogListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "change_list")]
    public async Task<IActionResult> ChangeList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetChangeLogListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "user_activty_list")]
    public async Task<IActionResult> UserActivityList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetUserActivityListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
}
