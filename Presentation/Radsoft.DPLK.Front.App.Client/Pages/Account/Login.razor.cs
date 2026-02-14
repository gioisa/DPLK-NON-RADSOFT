using Radsoft.DPLK.Front.App.Client.Attributes;
using Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog;
using System.Text.RegularExpressions;

namespace Radsoft.DPLK.Front.App.Client.Pages.Account;

public partial class Login : ComponentBase
{
    #region Override
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();

        var authState = await _UserService.GetAuthenticationStateAsync();
        var isAuth = authState.User.Identity?.IsAuthenticated ?? false;
        if (isAuth)
            DoRedirect();
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IBaseLocalService _BaseLocalService { get; set; }
    [Inject]
    private IUserAccountService _UserAccountService { get; set; }
    [Inject]
    private BitzArt.Blazor.Auth.IUserService<LoginModel> _UserService { get; set; }
    [Inject]
    private NavigationManager _NavManager { get; set; }
    //[SupplyParameterFromQuery(Name = "redirect")]
    //private string Redirect { get; set; } = "/";
    #endregion

    #region Field Element
    private MudForm _LoginForm;
    #endregion

    #region Field
    private bool _ShowNotificationPasswordReset = false;

    private bool _LoginFormIsValid;
    private bool _LoginFormIsLoading = false;

    private string _Username = string.Empty;
    private string _Password = string.Empty;

    private InputType _PasswordInput = InputType.Password;
    private bool _PasswordIsShow = false;
    private string _PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

    private string _EmailForgotPassword;
    private string _EmailForgotPasswordMasked;
    #endregion

    #region Method
    private void ShowHidePassword()
    {
        _PasswordInputIcon = _PasswordIsShow ? Icons.Material.Filled.VisibilityOff : Icons.Material.Filled.Visibility;
        _PasswordInput = _PasswordIsShow ? InputType.Password : InputType.Text;
        _PasswordIsShow = !_PasswordIsShow;
    }

    private void OnKeyPress(KeyboardEventArgs args)
    {
        if (args != null && args.Key != null && args.Key.Equals("Enter"))
            _ = DoLogin();
    }

    private async Task DoLogin()
    {
        if (_LoginForm != null)
            await _LoginForm.Validate();

        if (!_LoginFormIsValid)
            return;

        _LoginFormIsLoading = true;
        StateHasChanged();

        try
        {
            var authenticationResult = await _UserService.SignInAsync(new LoginModel
            {
                Username = _Username,
                Password = _Password
            });

            var code = 200;
            
            if (authenticationResult.Data.TryGetValue("Code", out object outCode))
            {
                if (outCode.GetType().Name.Equals(nameof(JsonElement)))
                    code = ((JsonElement)outCode).GetInt32();
            }

            if (authenticationResult.IsSuccess)
            {
                var userRole = string.Empty;
                if (authenticationResult.Data.TryGetValue("Role", out object outRole))
                {
                    if (outRole.GetType().Name.Equals(nameof(JsonElement)))
                        userRole = ((JsonElement)outRole).GetString();
                }

                var statusParticipant = StatusApproval.None.ToString();
                if (authenticationResult.Data.TryGetValue(CookieKey.StatusParticipant, out object outStatusParticipant))
                {
                    if (outStatusParticipant.GetType().Name.Equals(nameof(JsonElement)))
                        statusParticipant = ((JsonElement)outStatusParticipant).GetString();
                }

                if (statusParticipant == StatusApproval.Draft.ToString() && userRole == UserRole.Candidate.ToString())
                    _NavManager.NavigateTo("Registration", true);
                else
                    DoRedirect();
            }
            else if (!authenticationResult.IsSuccess && code != 500)
                _ = _DialogService.ShowError(message: authenticationResult.ErrorMessage);
            else
                _ = _DialogService.ShowError(message: $"Something went wrong while request at Login :: {authenticationResult.ErrorMessage}");
        }
        catch (Exception ex)
        {
            _ = _DialogService.ShowError(message: $"Something went wrong at Login :: {ex}");
        }

        _LoginFormIsLoading = false;
        StateHasChanged();
    }

    private void DoRedirect()
    {
        _NavManager.NavigateTo(_NavManager.BaseUri, true);

        //if (string.IsNullOrEmpty(Redirect) || Redirect.Equals("/"))
        //    _NavManager.NavigateTo(_NavManager.BaseUri, true);
        //else
        //{
        //    Redirect = Redirect.StartsWith("/") ? Redirect : $"/{Redirect}";
        //    _NavManager.NavigateTo(Redirect, true);
        //}
    }

    private async Task ShowDialogForgotPassword()
    {
        var dialog = await _DialogService.ShowAsync<DialogForgotPassword>("Forgot Password", DialogWidth.XS);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            var email = (string)dialogResult.Data;

            string[] emailSplit = email.Split('@');
            string[] domainSplit = emailSplit[1].Split('.');

            var a = Regex.Replace(emailSplit[0], @"(?<=[\w]{2})[\w\-._\+%]*(?=[\w]{1})", m => new string('*', m.Length));
            var b = Regex.Replace(domainSplit[0], @"(?<=[\w]{2})[\w\-._\+%]*(?=[\w]{0})", m => new string('*', m.Length));

            _EmailForgotPassword = email;
            _EmailForgotPasswordMasked = $"{a}@{b}.{domainSplit[1]}";

            _ShowNotificationPasswordReset = true;

            StateHasChanged();
        }
    }

    private async Task ResendEmail()
    {
        try
        {
            var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
            var res = await _UserAccountService.SendForgotPassword(new UserSendForgotPasswordRequest
            {
                Email = _EmailForgotPassword
            }, baseApiUrl);

            if (res.Succeeded)
                _Snackbar.ShowSuccess("Proses Successfully");
            else
                _Snackbar.ShowError($"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

    }

    private void ShowDialogRegistration() => _DialogService.ShowAsync<DialogRegistration>("Pendaftaran Baru", DialogWidth.SM);
    #endregion
}
