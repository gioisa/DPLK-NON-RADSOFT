using BitzArt.Blazor.Cookies;
using Microsoft.AspNetCore.Components.Routing;
using Radsoft.DPLK.Front.App.Client.Attributes;
using System.Security.Claims;

namespace Radsoft.DPLK.Front.App.Client.Layout;

public partial class MainContent : ComponentBase, IDisposable
{
    #region Override
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await CheckRegistration();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _NavManager.LocationChanged += LocationChanged;

            _LoggedUser = await _TokenService.GetUserInfo();
            StateHasChanged();

            foreach (var callback in _Callbacks)
            {
                callback();
            }
        }

        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ICookieService _CookieService { get; set; }
    [Inject]
    private BitzArt.Blazor.Auth.IUserService _UserService { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private NavigationManager _NavManager { get; set; }
    [Parameter]
    public RenderFragment ChildContent { get; set; }
    #endregion

    #region Field Public
    public LoggedUserInfoModel _LoggedUser = null;
    #endregion

    #region Field Element
    private NavMenu _NavMenu;
    #endregion

    #region Field
    private bool _IsLoading = false;
    private string _Title = string.Empty;

    private List<Action> _Callbacks = [];
    #endregion

    #region Method
    public void ShowLoading(bool value)
    {
        _IsLoading = value;
        StateHasChanged();
    }

    public void SetTitlePage(string currentPage)
    {
        _Title = "DPLK " + currentPage;
        StateHasChanged();
    }

    public void SetCallback(Action action)
    {
        _Callbacks.Add(action);
    }

    private async Task CheckRegistration()
    {
        if (!string.IsNullOrEmpty(_NavManager.ToBaseRelativePath(_NavManager.Uri)))
            return;

        var state = await _UserService.GetAuthenticationStateAsync();
        var isAuthenticated = state.User.Identity?.IsAuthenticated ?? false;
        if (!isAuthenticated)
            return;

        var role = state.User.FindFirst(a => a.Type == ClaimTypes.Role)?.Value ?? string.Empty;
        var status = await _CookieService.GetAsync(CookieKey.StatusParticipant);
        if (!string.IsNullOrEmpty(role) && role == UserRole.Candidate.ToString() && status.Value == StatusApproval.Draft.ToString())
            _NavManager.NavigateTo("Registration", true);
    }

    #region Nav
    private void LocationChanged(object sender, LocationChangedEventArgs args)
    {
        _NavMenu?.SetMenuActive();
    }

    #endregion

    public void Dispose()
    {
        _NavManager.LocationChanged -= LocationChanged;
    }
    #endregion
}
