using BitzArt.Blazor.Cookies;
using Radsoft.DPLK.Front.App.Client.Attributes;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Helpers;

public interface ITokenService
{
    Task<(string BaseUrlAPI, string Token)> GetToken();
    Task<LoggedUserInfoModel> GetUserInfo();
}

public class TokenService : ITokenService
{
    private readonly BitzArt.Blazor.Auth.IUserService _UserService;
    private readonly ICookieService _CookieService;
    private readonly NavigationManager _NavManager;

    public TokenService(
        BitzArt.Blazor.Auth.IUserService userService,
        ICookieService cookieService,
        NavigationManager navManager
        )
    {
        _UserService = userService;
        _CookieService = cookieService;
        _NavManager = navManager;
    }

    public async Task<(string BaseUrlAPI, string Token)> GetToken()
    {
        var state = await _UserService.GetAuthenticationStateAsync();
        var isAuthenticated = state.User.Identity?.IsAuthenticated ?? false;
        if (isAuthenticated)
        {
            var baseApiUrlCookie = await _CookieService.GetAsync(CookieKey.BaseApiUrl);
            var baseApiUrl = Uri.UnescapeDataString(baseApiUrlCookie.Value);
            var token = state.User.FindFirst("AccessToken")?.Value ?? string.Empty;
            return (baseApiUrl, token);
        }
        else
            await Logout();
        return (null, null);
    }

    public async Task<LoggedUserInfoModel> GetUserInfo()
    {
        var state = await _UserService.GetAuthenticationStateAsync();
        var isAuthenticated = state.User.Identity?.IsAuthenticated ?? false;
        if (isAuthenticated)
        {
            var loggedUserInfo = await _CookieService.GetAsync(CookieKey.LoggedUserInfo);
            if (loggedUserInfo != null)
            {
                var binaryData = Convert.FromBase64String(Uri.UnescapeDataString(loggedUserInfo.Value));
                var decodedData = Encoding.UTF8.GetString(binaryData);
                return JsonSerializer.Deserialize<LoggedUserInfoModel>(decodedData);
            }
            else
                await Logout();
        }
        else
            await Logout();
        return null;
    }

    private async Task Logout()
    {
        await _CookieService.RemoveAsync(CookieKey.BaseApiUrl);
        await _CookieService.RemoveAsync(CookieKey.StatusParticipant);
        await _CookieService.RemoveAsync(CookieKey.LoggedUserInfo);
        await _UserService.SignOutAsync();

        //var uri = _NavManager.ToBaseRelativePath(_NavManager.Uri);
        //uri = string.IsNullOrWhiteSpace(uri) ? "/" : uri;

        //_NavManager.NavigateTo($"/Account/Login?redirect={uri}", true);
        _NavManager.NavigateTo($"/Account/Login", true);

    }
}
