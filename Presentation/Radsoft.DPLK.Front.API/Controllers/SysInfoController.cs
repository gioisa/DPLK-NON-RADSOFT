using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;
using Radsoft.DPLK.Front.Core.Helpers;
using System.Reflection;

namespace Radsoft.DPLK.Front.API.Controllers;

[AllowAnonymous]
public class SysInfoController : BaseController<SysInfoController>
{
    private readonly IMemoryCache _MemoryCache;
    private readonly IPasswordHasherHelper _PasswordHasherHelper;
    private readonly ApplicationConfig _ApplicationConfig;


    public SysInfoController(
        IMemoryCache memoryCache,
        IPasswordHasherHelper passwordHasherHelper,
        IOptions<ApplicationConfig> applicationConfig)
    {
        _MemoryCache = memoryCache;
        _PasswordHasherHelper = passwordHasherHelper;
        _ApplicationConfig = applicationConfig.Value;
    }

    [HttpGet(template: "check_system")]
    public IActionResult CheckSystem()
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            var filePath = assembly.Location;
            var dotNetVersion = System.Environment.Version;
            var runtimeVersion = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
            var obj = new
            {
                DotNetVersion = dotNetVersion,
                RuntimeVersion = runtimeVersion,
                BaseUrlAPP = _Configuration.GetValue<string>("ApplicationConfig:AppUrl"),
                BaseUrlAPI = _Configuration.GetValue<string>("ApplicationConfig:ApiUrl"),
                BuildDate = System.IO.File.GetLastWriteTime(filePath).ToString("dd MMMM yyyy HH:mm:ss"),
                _ApplicationConfig.Integration
            };

            obj.Integration.Core.ApiTokenKeyName = "-";
            obj.Integration.Core.ApiTokenKeyValue = "-";

            return Ok(obj);
        }
        catch (Exception ex)
        {
            return Ok(ex.ToString());
        }
    }

    [HttpGet(template: "memory_cache")]
    public IActionResult GetMemoryCache()
    {
        List<string> keys = [];
        if (_MemoryCache is MemoryCache mc)
        {
            foreach (var item in mc.Keys)
            {
                keys.Add(item.ToString());
            }
        }
        return Ok(keys);
    }

    [HttpGet(template: "get_password_hash/{password}")]
    public IActionResult GetPasswordHash(string password)
    {
        var passwordHash = _PasswordHasherHelper.Hash(password);
        return Ok(passwordHash);
    }

    [HttpGet(template: "console_clear")]
    public IActionResult ConsoleClear()
    {
        Console.Clear();
        return Ok();
    }
}
