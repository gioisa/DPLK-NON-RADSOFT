namespace Radsoft.DPLK.Front.App.Client.Pages.Account.NewRegistration
{
    public partial class NewRegistrationCompany : ComponentBase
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
        private IBaseLocalService _BaseLocalService { get; set; }
        [Inject]
        private IUserAccountService _AccountUserService { get; set; }
        [Inject]
        private NavigationManager _NavManager { get; set; }
        #endregion

        #region Field Element
        private MudForm _RegisterCompanyForm;
        #endregion

        #region Field
        private bool _RegisterCompanyFormIsValid;
        private bool _RegisterCompanyFormIsLoading = false;

        private bool _ShowRegistrationSuccess = false;

        private string _NamaPt = string.Empty;
        private string _Email = string.Empty;
        private string _NamaPic = string.Empty;
        private string _NoPic = string.Empty;
        #endregion

        #region Method

        private async Task DoRegisterNewCompany()
        {
            if (_RegisterCompanyForm != null)
                await _RegisterCompanyForm.Validate();

            if (!_RegisterCompanyFormIsValid)
                return;
            _RegisterCompanyFormIsLoading = true;
            StateHasChanged();

            try
            {
                var baseApiUrlCompany = await _BaseLocalService.GetBaseApiUrl();
                var registerCompanyResult = await _AccountUserService.RegistrationGroup(new UserRegistrationGroupRequest
                {
                    CompanyName = _NamaPt,
                    Email = _Email,
                    PicName = _NamaPic,
                    PicPhoneNumber = _NoPic

                }, baseApiUrlCompany);

                if (registerCompanyResult.Succeeded)
                {
                    _ShowRegistrationSuccess = true;
                }
                else if (!registerCompanyResult.Succeeded && registerCompanyResult.Code != 500)
                {
                    _ = _DialogService.ShowWarning(message: registerCompanyResult.GetErrorMessage());
                }
                else
                {
                    _ = _DialogService.ShowError(message: $"Something went wrong while request at Register :: {registerCompanyResult.GetErrorMessage()}");
                }
            }
            catch (Exception ex)
            {
                _ = _DialogService.ShowError(message: $"Something went wrong at Register :: {ex}");
            }

            _RegisterCompanyFormIsLoading = false;
            StateHasChanged();
        }
        #endregion
    }
}
