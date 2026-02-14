namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog
{
    public partial class DialogVerifikasiPicCompany : ComponentBase
    {
        #region Override
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _ = DoVerifyCompanyPic();
            }

            await base.OnAfterRenderAsync(firstRender);
        }
        #endregion
        
        #region Inject, Cascading, Parameter
        [Inject]
        private ISnackbar _Snackbar { get; set; }
        [Inject]
        private IUserAccountService _EndUserService { get; set; }
        [Inject]
        private IDialogService _DialogService { get; set; }
        [Inject]
        private IBaseLocalService _BaseLocalService { get; set; }
        [CascadingParameter]
        private IMudDialogInstance _MudDialog { get; set; }

        [Parameter]
        public string PicNip { get; set; }
        [Parameter]
        public string PicEmail { get; set; }
        [Parameter]
        public string CompanyEmail { get; set; }
        #endregion
        
        #region Field
        private bool _DialogVerifiedIsLoading;
        private GetUserVerificationGroupPicResponse _verificationData = null;
        #endregion
        
        #region Method

        private async Task DoVerifyCompanyPic()
        {
            _DialogVerifiedIsLoading = true;
            StateHasChanged();

            try
            {
                var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
                var resultData = await _EndUserService.GetVerificationGroupPic(new GetUserVerificationGroupPicRequest
                {
                    PicNip = PicNip,
                    PicEmail = PicEmail,
                    CompanyEmail = CompanyEmail
                }, baseApiUrl);

                if (resultData.Succeeded)
                    _verificationData = resultData.Data;
                else if (resultData.Code != 500)
                {
                    await _DialogService.ShowWarning(title: "perhatian", message: resultData.GetErrorMessage());
                    _MudDialog.Close(DialogResult.Cancel());
                }
                else
                {
                    await _DialogService.ShowError(message: $"Something went wrong while request at Register :: {resultData.GetErrorMessage()}");
                    _MudDialog.Close(DialogResult.Cancel());
                }
            }
            catch (Exception ex)
            {
                _Snackbar.ShowError($"Something went wrong at GetCashRef :: {ex.Message}");
            }
            _DialogVerifiedIsLoading = false;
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
