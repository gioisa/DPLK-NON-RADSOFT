using BitzArt.Blazor.Auth;
using BitzArt.Blazor.Cookies;
using Radsoft.DPLK.Front.App.Client.Attributes;
using Radsoft.DPLK.Front.App.Client.Models;
using Radsoft.DPLK.Front.App.Client.Services;
using System.Text;
using System.Text.Json;

namespace Radsoft.DPLK.Front.App;

public class AuthenticationService : BitzArt.Blazor.Auth.Server.AuthenticationService<LoginModel>
{
    private readonly IConfiguration _Configuration;
    private readonly IUserAccountService _UserAccountService;
    private readonly ICookieService _CookieService;

    public AuthenticationService(
        IConfiguration configuration,
        IUserAccountService userAccountService,
        ICookieService cookieService)
    {
        _Configuration = configuration;
        _UserAccountService = userAccountService;
        _CookieService = cookieService;
    }

    public override async Task<AuthenticationResult> SignInAsync(LoginModel signInPayload, CancellationToken cancellationToken = default)
    {
        AuthenticationResult result = new(false, null);
        try
        {
            var baseApiUrl = _Configuration.GetValue<string>("APIUrl");
            var resLogin = await _UserAccountService.Login(signInPayload.Username, signInPayload.Password, baseApiUrl);

            var data = new Dictionary<string, object>
            {
                ["Code"] = resLogin.Code
            };

            if (resLogin.Succeeded)
            {
                data.Add("Role", resLogin.Data.User.Role.ToString());
                data.Add(CookieKey.StatusParticipant, resLogin.Data.User.StatusParticipant.ToString());

                var json = JsonSerializer.Serialize(resLogin.Data.User);
                var bytes = Encoding.UTF8.GetBytes(json);
                var base64 = Convert.ToBase64String(bytes);

                await _CookieService.SetAsync(CookieKey.LoggedUserInfo, base64, resLogin.Data.ExpiredAt, false, false, BitzArt.Blazor.Cookies.SameSiteMode.Strict);
                await _CookieService.SetAsync(CookieKey.BaseApiUrl, baseApiUrl, resLogin.Data.ExpiredAt, false, false, BitzArt.Blazor.Cookies.SameSiteMode.Strict);
                await _CookieService.SetAsync(CookieKey.StatusParticipant, resLogin.Data.User.StatusParticipant.ToString(), resLogin.Data.ExpiredAt, false, false, BitzArt.Blazor.Cookies.SameSiteMode.Strict);

                var jwtPair = new JwtPair(resLogin.Data.RawToken, resLogin.Data.ExpiredAt, resLogin.Data.RefreshToken, resLogin.Data.ExpiredAt);

                result = AuthenticationResult.Success(jwtPair, data);
            }
            else if (!resLogin.Succeeded && resLogin.Code != 500)
                result = AuthenticationResult.Failure(resLogin.GetErrorMessage(), data);
            else
                result = AuthenticationResult.Failure($"Something went wrong while request at AuthenticationService.GetSignInResultAsync :: {resLogin.GetErrorMessage()}", data);
        }
        catch (Exception ex)
        {
            result = Failure($"Something went wrong at AuthenticationService.SignInAsync :: {ex}");
        }
        return result;
    }

    public override Task<AuthenticationResult> RefreshJwtPairAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
