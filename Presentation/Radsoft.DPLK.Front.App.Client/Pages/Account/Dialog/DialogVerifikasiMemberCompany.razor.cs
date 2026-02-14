namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog
{
    public partial class DialogVerifikasiMemberCompany : ComponentBase
    {
        #region Override
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _ = DoVerifyCompanyMember();
            }

            await base.OnAfterRenderAsync(firstRender);
        }
        #endregion
        
        #region Inject, Cascading, Parameter
        [Inject]
        private ISnackbar _Snackbar { get; set; }
        [Inject]
        private IUserAccountService _UserAccountService { get; set; }
        [Inject]
        private IDialogService _DialogService { get; set; }
        [Inject]
        private IBaseLocalService _BaseLocalService { get; set; }
        [CascadingParameter]
        private IMudDialogInstance _MudDialog { get; set; }

        [Parameter]
        public string Email { get; set; }
        [Parameter]
        public string Nip { get; set; }
        [Parameter]
        public DateTime DateOfBirth { get; set; }
        #endregion

        #region Field
        private bool _DialogMemberIsLoading;
        private GetUserVerificationGroupMemberResponse _verificationData = null;
        #endregion

        #region Method
        private async Task DoVerifyCompanyMember()
        {
            _DialogMemberIsLoading = true;
            StateHasChanged();

            try
            {
                var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
                var result = await _UserAccountService.GetVerificationGroupMember(new GetUserVerificationGroupMemberRequest
                {
                    Email = Email,
                    Nip = Nip,
                    DateOfBirth = DateOfBirth
                }, baseApiUrl);

                if (result.Succeeded)
                    _verificationData = result.Data;

                else if (result.Code != 500)
                {
                    await _DialogService.ShowWarning(title: "perhatian", message: result.GetErrorMessage());
                    _MudDialog.Close(DialogResult.Cancel());
                }
                else
                {
                    await _DialogService.ShowError(message: $"Something went wrong while request at Register :: {result.GetErrorMessage()}");
                    _MudDialog.Close(DialogResult.Cancel());
                }
            }
            catch (Exception ex)
            {
                _Snackbar.ShowError($"Something went wrong at GetCashRef :: {ex.Message}");
            }

            _DialogMemberIsLoading = false;
            StateHasChanged();
        }

        private void Cancel()
        {
            _MudDialog.Close(DialogResult.Cancel());
        }

        private void Submit()
        {
            _MudDialog.Close(DialogResult.Ok(_verificationData));
        }
        #endregion
    }
}
