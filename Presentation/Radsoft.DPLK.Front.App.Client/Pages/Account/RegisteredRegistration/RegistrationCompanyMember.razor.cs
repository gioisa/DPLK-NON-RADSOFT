using Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog;

namespace Radsoft.DPLK.Front.App.Client.Pages.Account.RegisteredRegistration
{
    public partial class RegistrationCompanyMember  : ComponentBase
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
        
        #region Field element
        private MudForm _VerifiedMemberForm;
        private MudForm _ActivationMemberForm;
        #endregion

        #region Field
        private bool _VerifiedMemberIsValid;
        private bool _VerifiedMemberIsLoading;
        private bool _isVerifiedMemberForm = true;

        private bool _ShowRegistrationSuccess = false;

        private bool _ActivationMemberFormIsValid;
        private bool _ActivationMemberFormIsLoading;

        private string _Nip = string.Empty;
        private string _Email = string.Empty;
        private DateTime? _DateOfBirth;

        private InputType _PasswordInput = InputType.Password;
        private string _PasswordMember = string.Empty;
        private bool _PasswordIsShow = false;
        private string _PasswordInputIcon = Icons.Material.Filled.VisibilityOff;

        private InputType _ConfirmPasswordInput = InputType.Password;
        private string _ConfirmPasswordMember = string.Empty;
        private string _ConfirmPasswordInputIcon = Icons.Material.Filled.VisibilityOff;
        private bool _ConfirmPasswordIsShow = false;

        private GetUserVerificationGroupMemberResponse _VerificationData = null;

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
        
        private async Task ShowDialogVerifikasiMember()
        {
            if (_VerifiedMemberForm != null)
            {
                await _VerifiedMemberForm.Validate();
                if (_VerifiedMemberIsValid)
                {
                    var parameters = new DialogParameters
                    {
                        { "Nip", _Nip },
                        { "Email", _Email },
                        { "DateOfBirth", _DateOfBirth }
                    };
                    var dialog = await _DialogService.ShowAsync<DialogVerifikasiMemberCompany>("Konfirmasi Data Member Anda", parameters);
                    var result = await dialog.Result;
                    if (!result.Canceled)
                    {
                        _VerificationData = (GetUserVerificationGroupMemberResponse)result.Data;
                        _isVerifiedMemberForm = false;
                        StateHasChanged();
                    }
                }
            }
        }
        private async Task AktivasiEmailMember()
        {
            if (_ActivationMemberForm != null)
            {
                await _ActivationMemberForm.Validate();
            }

            if (!_ActivationMemberFormIsValid)
                return;
            if (_PasswordMember != _ConfirmPasswordMember)
            {
                _ = _DialogService.ShowWarning(message: $"Password Is Not Match");
            }

            _ActivationMemberFormIsLoading = true;
            StateHasChanged();

            try
            {
                var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
                var resultData = await _UserAccountService.ActivationAccountGroupMember(new UserActivationAccountGroupMemberRequest
                {
                    ParticipantGroupId = _VerificationData.ParticipantGroupId,
                    ParticipantMemberId = _VerificationData.ParticipantMemberId,
                    Status = _VerificationData.Status,
                    Email = _Email,
                    Password = _PasswordMember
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
            _ActivationMemberFormIsLoading = false;
            StateHasChanged();

        }
        #endregion
    }
}
