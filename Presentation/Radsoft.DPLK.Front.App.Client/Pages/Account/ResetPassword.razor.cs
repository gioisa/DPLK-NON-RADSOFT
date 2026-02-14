namespace Radsoft.DPLK.Front.App.Client.Pages.Account;

public partial class ResetPassword : ComponentBase
{
    #region Override
    protected override async Task OnInitializedAsync()
    {
        if (Token == Guid.Empty)
            _NavManager.NavigateTo("Account/Login", true);

        await base.OnInitializedAsync();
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
    private NavigationManager _NavManager { get; set; }
    [SupplyParameterFromQuery(Name = "token")]
    public Guid Token { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    #endregion

    #region Field
    private bool _ShowNotificationChangePassword = false;
    private bool _FormIsValid;
    private bool _FormIsLoading;

    private string _Password = string.Empty;
    private string _ConfirmPassword = string.Empty;

    private InputType _PasswordInput = InputType.Password;
    private bool _PasswordIsShow = false;
    private string _PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

    private InputType _ConfirmPasswordInput = InputType.Password;
    private bool _ConfirmPasswordIsShow = false;
    private string _ConfirmPasswordInputIcon = Icons.Material.Filled.VisibilityOff;
    #endregion

    #region Method
    private void ShowHidePassword()
    {
        _PasswordInputIcon = _PasswordIsShow ? Icons.Material.Filled.VisibilityOff : Icons.Material.Filled.Visibility;
        _PasswordInput = _PasswordIsShow ? InputType.Password : InputType.Text;
        _PasswordIsShow = !_PasswordIsShow;
    }

    private void ShowHideConfirmPassword()
    {
        _ConfirmPasswordInputIcon = _ConfirmPasswordIsShow ? Icons.Material.Filled.VisibilityOff : Icons.Material.Filled.Visibility;
        _ConfirmPasswordInput = _ConfirmPasswordIsShow ? InputType.Password : InputType.Text;
        _ConfirmPasswordIsShow = !_ConfirmPasswordIsShow;
    }

    private async Task ChangePassword()
    {
        await _Form.Validate();

        if (!_FormIsValid)
            return;

        if (!await _DialogService.Confirm())
            return;

        _FormIsLoading = true;
        StateHasChanged();

        try
        {
            var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
            var res = await _UserAccountService.ChangePasswordByToken(new UserChangePasswordByTokenRequest
            {
                Token = Token,
                NewPassword = _Password
            }, baseApiUrl);

            if (res.Succeeded)
                _ShowNotificationChangePassword = true;
            else
                _Snackbar.ShowError($"Something went wrong while request at ChangePassword :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at ChangePassword :: {ex.Message}");
        }

        _FormIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
