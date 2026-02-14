namespace Radsoft.DPLK.Front.App.Client.Pages.Account;

public partial class ChangePassword : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {

        }

        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IUserService _UserService { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    #endregion

    #region Field
    private bool _FormIsLoading;
    private bool _FormIsValid;

    private string _OldPassword = string.Empty;
    private string _Password = string.Empty;
    private string _ConfirmPassword = string.Empty;

    private InputType _OldPasswordInput = InputType.Password;
    private bool _OldPasswordIsShow = false;
    private string _OldPasswordInputIcon = Icons.Material.Filled.VisibilityOff;

    private InputType _PasswordInput = InputType.Password;
    private bool _PasswordIsShow = false;
    private string _PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

    private InputType _ConfirmPasswordInput = InputType.Password;
    private bool _ConfirmPasswordIsShow = false;
    private string _ConfirmPasswordInputIcon = Icons.Material.Filled.VisibilityOff;
    #endregion

    #region Method
    private void ShowHideOldPassword()
    {
        _OldPasswordInputIcon = _OldPasswordIsShow ? Icons.Material.Filled.VisibilityOff : Icons.Material.Filled.Visibility;
        _OldPasswordInput = _OldPasswordIsShow ? InputType.Password : InputType.Text;
        _OldPasswordIsShow = !_OldPasswordIsShow;
    }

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

    private async Task DoChangePassword()
    {
        await _Form.Validate();

        if (!_FormIsValid)
            return;

        if (_Password != _ConfirmPassword)
        {
            _ = _DialogService.ShowWarning(message: "Password tidak sesuai!");
            return;
        }

        if (!await _DialogService.Confirm())
            return;

        _FormIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _UserService.ChangePassword(new UserChangePasswordRequest
            {
                OldPassword = _OldPassword,
                NewPassword = _Password
            });

            if (res.Succeeded)
            {
                _OldPassword = string.Empty;
                _Password = string.Empty;
                _ConfirmPassword = string.Empty;
                _Snackbar.ShowSuccess("Perubahan Berhasil");
            }
            else if (!res.Succeeded && res.Code != 500)
                _ = _DialogService.ShowWarning(message: res.GetErrorMessage());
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
