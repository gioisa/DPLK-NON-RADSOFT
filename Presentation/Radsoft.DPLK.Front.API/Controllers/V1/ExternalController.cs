using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers.V1;

public class ExternalController : BaseController<ExternalController>
{
    [HttpPost(template: "GroupContribution/update_status")]
    [RequestTimeout(1800000)]
    public async Task<IActionResult> GroupContributionUpdateStatus([FromBody] UpdateFromCoreGroupContributionRequest request)
    {
        return Wrapper(await _Mediator.Send(request));
    }
}
