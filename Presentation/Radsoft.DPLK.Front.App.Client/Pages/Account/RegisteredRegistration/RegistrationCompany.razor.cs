using Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog;

namespace Radsoft.DPLK.Front.App.Client.Pages.Account.RegisteredRegistration
{
    public partial class RegistrationCompany : ComponentBase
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

        #endregion

        #region Field
        private bool _ShowRegistrationSuccess = false;

        private string _PasswordPic = string.Empty;
        private string _ConfirmPasswordPic = string.Empty;

        private InputType _PasswordInput = InputType.Password;
        private string _Password = string.Empty;
        private bool _PasswordIsShow = false;
        private string _PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

        private InputType _ConfirmPasswordInput = InputType.Password;
        private string _ConfirmPassword = string.Empty;
        private bool _ConfirmPasswordIsShow = false;
        private string _ConfirmPasswordInputIcon = Icons.Material.Filled.VisibilityOff;

        private MudForm _VerifiedPicForm;
        private bool _VerifiedPicIsValid;
        private bool _VerifiedPicIsLoading;
        private bool _isVerifiedPicForm = true;
        
        private MudForm _ActivationPicForm;
        private bool _ActivationPicFormIsValid;
        private bool _ActivationPicFormIsLoading;

        private string _PicNip = string.Empty;
        private string _PicEmail = string.Empty;
        private string _CompanyEmail = string.Empty;

        private GetUserVerificationGroupPicResponse _VerificationData = null;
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

        private async Task ShowDialogVerifikasiPic()
        {
            if (_VerifiedPicForm != null)
            {
                await _VerifiedPicForm.Validate();
                if (_VerifiedPicIsValid)
                {
                    var parameters = new DialogParameters
                    {
                        {"PicNip", _PicNip},
                        {"PicEmail", _PicEmail},
                        {"CompanyEmail", _CompanyEmail}
                    };

                    var dialog = await _DialogService.ShowAsync<DialogVerifikasiPicCompany>("Verifikasi Data Pic Anda", parameters);
                    var result = await dialog.Result;
                    if (!result.Canceled)
                    {
                        _VerificationData = (GetUserVerificationGroupPicResponse)result.Data;
                        _isVerifiedPicForm = false;
                        StateHasChanged();
                    }
                }
            }
        }

        private async Task AktivasiEmailPic()
        {
            if (_VerifiedPicForm != null)
            {
                await _VerifiedPicForm.Validate();
            }

            if (!_ActivationPicFormIsValid)
            {
                return;
            }

            if (_Password != _ConfirmPassword)
            {
                _ = _DialogService.ShowWarning(message: $"Password Is Not Match");
            }
            _ActivationPicFormIsLoading = true;
            StateHasChanged();


            try
            {
                var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
                var resultData = await _UserAccountService.ActivationAccountGroupPic(new UserActivationAccountGroupPicRequest
                {
                    ParticipantGroupId = _VerificationData.ParticipantGroupId,
                    ParticipantPicId = _VerificationData.ParticipantPicId,
                    Status = _VerificationData.Status,
                    Password = _PasswordPic,
                    PicEmail = _PicEmail
                }, baseApiUrl);
                if (resultData.Succeeded)
                {
                    _ShowRegistrationSuccess = true;
                }
                else if (resultData.Code != 500)
                {
                    _ = _DialogService.ShowWarning(title: "Perhatian", message: resultData.GetErrorMessage());
                }
                else
                {
                    _ = _DialogService.ShowError(message: $"Something went wrong while request at Register Individu :: {resultData.GetErrorMessage()}");
                }
            }
            catch (Exception ex)
            {
                _Snackbar.ShowError(message: $"Something Went Wrong At Register Individu :: {ex}");
            }

            _ActivationPicFormIsLoading = false;
            StateHasChanged();
            #endregion
        }
    }
}
