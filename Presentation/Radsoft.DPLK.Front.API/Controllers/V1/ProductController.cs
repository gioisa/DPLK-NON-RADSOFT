using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class ProductController : BaseController<ProductController>
{
    [HttpGet(template: "get_by_core_id/{coreId}")]
    public async Task<IActionResult> GetByCoreId(long coreId)
    {
        var req = new GetProductByCoreIdRequest
        {
            CoreId = coreId
        };
        return Wrapper(await _Mediator.Send(req), req);
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetProductListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

}

