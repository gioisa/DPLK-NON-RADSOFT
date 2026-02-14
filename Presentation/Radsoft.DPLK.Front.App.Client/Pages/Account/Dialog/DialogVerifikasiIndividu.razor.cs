namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog
{
    public partial class DialogVerifikasiIndividu : ComponentBase
    {
        #region Override
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _ = DoVerifyIndividu();
            }

            await base.OnAfterRenderAsync(firstRender);
        }
        #endregion

        #region Inject, Cascading, Parameter
        [Inject]
        private ISnackbar _Snackbar { get; set; }
        [Inject]
        private IUserAccountService _UserService { get; set; }
        [Inject]
        private IDialogService _DialogService { get; set; }
        [Inject]
        private IBaseLocalService _BaseLocalService { get; set; }
        [CascadingParameter]
        private IMudDialogInstance _MudDialog { get; set; }
        
        [Parameter]
        public string Email { get; set; }
        [Parameter]
        public string IdCardNumber { get; set; }
        [Parameter]
        public DateTime DateOfBirth { get; set; }
        #endregion

        #region Field
        private bool _DialogIsLoading;
        private  GetUserVerificationIndividuResponse _VerificationData = null;
        #endregion

        #region Method
        private async Task DoVerifyIndividu()
        {
            _DialogIsLoading = true;
            StateHasChanged();

            try
            {
                var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
                var res = await _UserService.GetVerificationIndividu(new GetUserVerificationIndividuRequest
                {
                    Email = Email,
                    DateOfBirth = DateOfBirth,
                    IdCardNumber = IdCardNumber
                }, baseApiUrl);

                if (res.Succeeded)
                    _VerificationData = res.Data;

                else if (res.Code != 500)
                {
                    await _DialogService.ShowWarning(title: "perhatian", message: res.Message);
                    _MudDialog.Close(DialogResult.Cancel());
                }
                else
                {
                    await _DialogService.ShowError(message: $"Something went wrong while request at Register :: {res.GetErrorMessage()}");
                    _MudDialog.Close(DialogResult.Cancel());
                }
            }
            catch (Exception ex)
            {
                _Snackbar.ShowError($"Something went wrong at GetCashRef :: {ex.Message}");
            }

            _DialogIsLoading = false;
            StateHasChanged();
        }

        private void Cancel()
        { 
            _MudDialog.Close(DialogResult.Cancel());
        }

        private void Submit()
        {
            _MudDialog.Close(DialogResult.Ok(_VerificationData));
        }
        #endregion
    }
}
