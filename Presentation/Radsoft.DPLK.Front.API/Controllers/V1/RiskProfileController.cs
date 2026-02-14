using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public class RiskProfileController : BaseController<RiskProfileController>
{
    [HttpPost(template: "list_question")]
    public async Task<IActionResult> ListQuestion([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetRiskProfileQuestionListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "list_scoring")]
    public async Task<IActionResult> ListScoring([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetRiskProfileScoringListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
}
