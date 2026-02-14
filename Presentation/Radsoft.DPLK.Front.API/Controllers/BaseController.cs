using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Radsoft.DPLK.Front.Core.Helpers;

namespace Radsoft.DPLK.Front.API.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseController<TController> : Controller
{
    private ILogger<TController> _LoggerInstance;
    private IMediator _MediatorInstance;
    private IMapper _MapperInstance;
    private ITokenHelper _TokenHelperInstance;
    private IConfiguration _ConfigurationInstance;
    private ICompressHelper _CompressHelperInstance;

    protected ILogger<TController> _Logger => _LoggerInstance ??= HttpContext.RequestServices.GetService<ILogger<TController>>();
    protected IMediator _Mediator => _MediatorInstance ??= HttpContext.RequestServices.GetService<IMediator>();
    protected IMapper _Mapper => _MapperInstance ??= HttpContext.RequestServices.GetService<IMapper>();
    protected ITokenHelper _TokenHelper => _TokenHelperInstance ??= HttpContext.RequestServices.GetService<ITokenHelper>();
    protected IConfiguration _Configuration => _ConfigurationInstance ??= HttpContext.RequestServices.GetService<IConfiguration>();
    protected ICompressHelper _CompressHelper => _CompressHelperInstance ??= HttpContext.RequestServices.GetService<ICompressHelper>();

    protected IActionResult Wrapper<TResponse>(TResponse response, object request)
    {
        var loggedUser = LoggedUser;
        if (loggedUser != null && loggedUser.User != null)
        {
            byte[] requestCompress = [];
            if (request is not null)
                requestCompress = _CompressHelper.CompressString(JsonConvert.SerializeObject(request));

            byte[] responseCompress = [];
            if (response is not null)
                responseCompress = _CompressHelper.CompressString(JsonConvert.SerializeObject(response));

            _Mediator.Enqueue($"UserAccountId '{loggedUser.User.UserAccountId}' Request API '{Request.Path.Value}'", new AddApiLogRequest
            {
                UserAccountId = loggedUser.User.UserAccountId,
                EndPoint = Request.Path.Value,
                Request = requestCompress,
                Response = responseCompress,
            });
        }

        dynamic result = response!;
        int code = result.Code;
        return StatusCode(code, result);
    }

    protected IActionResult Wrapper<TResponse>(TResponse response)
    {
        dynamic result = response!;
        int code = result.Code;
        return StatusCode(code, result);
    }

    protected LoggedUserModel LoggedUser
    {
        get
        {
            LoggedUserModel result = new();
            if (HttpContext.Request.Headers.TryGetValue("Authorization", out var requestKey))
            {
                if (requestKey.Count > 0)
                {
                    var key = requestKey.First().Split(' ');
                    if (key.Length == 2 && key[0].ToLower().Trim() == "bearer")
                    {
                        var decode_token = _TokenHelper.DecodeToken(key[1]);
                        if (decode_token.Succeeded)
                            return decode_token.Data;
                    }
                }
            }
            return result;
        }
    }
}
