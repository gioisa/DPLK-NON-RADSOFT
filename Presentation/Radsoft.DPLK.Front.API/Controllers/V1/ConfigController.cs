using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Core.Attributes;


namespace Radsoft.DPLK.Front.API.Controllers;

public class ConfigController : BaseController<ConfigController>
{
    [HttpGet(template: "get_email")]
    public async Task<IActionResult> GetConfigEmail()
    {
        return Wrapper(await _Mediator.Send(new GetConfigEmailRequest()), null);
    }

    [HttpGet(template: "get_setting")]
    public async Task<IActionResult> GetConfigSetting()
    {
        return Wrapper(await _Mediator.Send(new GetConfigSettingRequest()), null);
    }

    [HttpPost(template: "save_email")]
    public async Task<IActionResult> SaveConfigEmail([FromBody] EmailConfig request)
    {
        var _request = _Mapper.Map<SaveConfigEmailRequest>(request);
        _request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(_request), request);
    }

    [HttpPost(template: "save_setting")]
    public async Task<IActionResult> SaveConfigSetting([FromBody] SettingConfig request)
    {
        var _request = _Mapper.Map<SaveConfigSettingRequest>(request);
        _request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(_request), request);
    }
}
