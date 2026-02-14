using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class TaxSettingController : BaseController<TaxSettingController>
{
    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetTaxSettingListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "ptkp_status_setting_list")]
    public async Task<IActionResult> PtkpStatusSettingList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetPtkpstatusSettingListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "pph21_progressive_rate_list")]
    public async Task<IActionResult> Pph21Progressive_rate_list([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetPph21ProgressiveRateListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
}

