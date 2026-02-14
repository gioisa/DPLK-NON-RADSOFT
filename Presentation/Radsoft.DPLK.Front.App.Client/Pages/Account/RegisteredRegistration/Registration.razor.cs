using Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog;

namespace Radsoft.DPLK.Front.App.Client.Pages.Account.RegisteredRegistration
{
    public partial class Registration : ComponentBase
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
        private IBaseLocalService _BaseLocalService { get; set; }
        [Inject]
        private IUserAccountService _UserAccountService { get; set; }
        #endregion

        #region Field Element
        private MudForm _VerifiedForm;
        private MudForm _ActivationForm;
        #endregion

        #region Field
        private bool _VerifiedFormIsValid;
        private bool _VerifiedFormIsLoading;
        private bool _isFormVerification = true;

        private bool _ActivationFormIsValid;
        private bool _ActivationFormIsLoading;

        private bool _ShowRegistrationSuccess = false;

        private string Email = string.Empty;
        private string IdCardNumber = string.Empty;
        private DateTime? DateOfBirth;

        private GetUserVerificationIndividuResponse _VerificationData = null;

        private InputType _PasswordInput = InputType.Password;
        private string _Password = string.Empty;
        private bool _PasswordIsShow = false;
        private string _PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

        private InputType _ConfirmPasswordInput = InputType.Password;
        private string _ConfirmPassword = string.Empty;
        private bool _ConfirmPasswordIsShow = false;
        private string _ConfirmPasswordInputIcon = Icons.Material.Filled.VisibilityOff;
        #endregion

        #region Method
        private void DatePickerTextChanged(DateTime? newDate)
        {
            DateOfBirth = newDate.Value;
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


        private async Task ShowDialogVerifikasiIndividu()
        {

            if (_VerifiedForm != null)
            {
                await _VerifiedForm.Validate();
                if (_VerifiedFormIsValid)
                {
                    var parameters = new DialogParameters
                    {
                         { "Email", Email },
                         { "IdCardNumber", IdCardNumber },
                         { "DateOfBirth", DateOfBirth }
                        
                    };

                    var dialog = await _DialogService.ShowAsync<DialogVerifikasiIndividu>("Konfirmasi Data Pribadi", parameters);
                    var result = await dialog.Result;
                    if (!result.Canceled)
                    {
                        _isFormVerification = false;
                        _VerificationData = (GetUserVerificationIndividuResponse)result.Data;
                        StateHasChanged();
                    }
                }
            }
        }


        private async Task AktivasiEmailIndividu()
        {

            if (_ActivationForm != null)
            {
                await _ActivationForm.Validate();
            }

            if (!_ActivationFormIsValid)
                return;

            if (_Password != _ConfirmPassword)
            {
                _ = _DialogService.ShowWarning(message: $"Password Is Not Match");
            }

            _ActivationFormIsLoading = true;
            StateHasChanged();

            try
            {
                var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
                var registerResult = await _UserAccountService.ActivationAccountIndividu(new UserActivationAccountIndividuRequest
                {
                    ParticipantId = _VerificationData.ParticipantId,
                    Status = _VerificationData.Status,
                    Email = _VerificationData.Email,
                    Password = _Password
                }, baseApiUrl);

                if (registerResult.Succeeded)
                {
                    _ShowRegistrationSuccess = true;
                }
                else if (registerResult.Code != 500)
                {
                    _ = _DialogService.ShowWarning(title: "Perhatian", message: registerResult.GetErrorMessage());
                }
                else
                {
                    _ = _DialogService.ShowError(message: $"Something went wrong while request at Register Individu :: {registerResult.GetErrorMessage()}");
                }
            }
            catch (Exception ex)
            {
                _Snackbar.ShowError(message: $"Something Went Wrong At Register Individu :: {ex}");
            }

            _ActivationFormIsLoading = false;
            StateHasChanged();
        }

        #endregion
    }
}
