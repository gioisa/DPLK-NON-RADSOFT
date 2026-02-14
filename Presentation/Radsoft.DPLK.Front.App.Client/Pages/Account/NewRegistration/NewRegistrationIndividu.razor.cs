namespace Radsoft.DPLK.Front.App.Client.Pages.Account.NewRegistration
{
    public partial class NewRegistrationIndividu : ComponentBase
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
        private IDialogService _DialogService { get; set; }
        [Inject]
        private IUserAccountService _UserService { get; set; }
        [Inject]
        private IBaseLocalService _BaseLocalService { get; set; }
        #endregion

        #region Field Element
        private MudForm _RegisterForm;
        #endregion

        #region Field
        private bool _RegisterFormIsValid;
        private bool _RegisterFormIsLoading = false;

        private bool _ShowRegistrationSuccess = false;

        private string _Email = string.Empty;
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

        private async Task DoRegister()
        {
            if (_RegisterForm != null)
                await _RegisterForm.Validate();

            if (!_RegisterFormIsValid)
                return;
            if (_Password != _ConfirmPassword)
            {
                _ = _DialogService.ShowWarning(message: $"Password Is Not Match");
                return;
            }

            _RegisterFormIsLoading = true;
            StateHasChanged();

            try
            {
                var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
                var registerResult = await _UserService.RegistrationIndividu(new UserRegistrationIndividuRequest
                {
                    Email = _Email,
                    Password = _Password

                }, baseApiUrl);

                if (registerResult.Succeeded)
                {
                    _ShowRegistrationSuccess = true;
                }
                else if (!registerResult.Succeeded && registerResult.Code != 500)
                {
                    _ = _DialogService.ShowWarning(message: registerResult.GetErrorMessage());
                }
                else
                {
                    _ = _DialogService.ShowError(message: $"Something went wrong while request at Register :: {registerResult.GetErrorMessage()}");
                }
            }
            catch (Exception ex)
            {
                _ = _DialogService.ShowError(message: $"Something went wrong at Register :: {ex}");
            }

            _RegisterFormIsLoading = false;
            StateHasChanged();
        }
        #endregion
    }
}
