using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class PdpsettingController : BaseController<PdpsettingController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetPdpsettingByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetPdpsettingListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "get_by_organization")]
    public async Task<IActionResult> GetById([FromBody] GetPdpDetailByOrganizationRequest request)
    {
        return Wrapper(await _Mediator.Send(request), new { request });
    }
}

