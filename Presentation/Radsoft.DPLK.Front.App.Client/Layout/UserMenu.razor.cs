using BitzArt.Blazor.Cookies;
using Radsoft.DPLK.Front.App.Client.Attributes;

namespace Radsoft.DPLK.Front.App.Client.Layout;

public partial class UserMenu : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Parameter, Cascading
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private ICookieService _CookieService { get; set; }
    [Inject]
    private BitzArt.Blazor.Auth.IUserService _UserService { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private NavigationManager _NavManager { get; set; }
    [CascadingParameter]
    private MainContent _MainContent { get; set; }
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    #endregion

    #region Method
    private async Task DoLogOut()
    {
        if (!await _DialogService.Confirm())
            return;

        _MainContent.ShowLoading(true);

        try
        {
            await _CookieService.RemoveAsync(CookieKey.BaseApiUrl);
            await _CookieService.RemoveAsync(CookieKey.StatusParticipant);
            await _CookieService.RemoveAsync(CookieKey.LoggedUserInfo);
            await _UserService.SignOutAsync();

            //var currentPage = _NavManager.ToBaseRelativePath(_NavManager.Uri);
            //currentPage = string.IsNullOrWhiteSpace(currentPage) ? "/" : currentPage;

            _MainContent.ShowLoading(false);

            //_NavManager.NavigateTo($"/Account/Login?redirect={currentPage}", true);
            _NavManager.NavigateTo($"/Account/Login", true);
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at DoLogout :: {ex.Message}");
            _MainContent.ShowLoading(false);
        }
    }
    #endregion
}
