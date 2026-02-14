namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Dialog;

public partial class  DialogForgotPassword : ComponentBase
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
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    #endregion

    #region Field
    private bool _FormIsValid;
    private bool _IsLoading = false;

    private string _Email;
    private string _ConfirmEmail;
    #endregion

    #region Method
    private async Task Submit()
    {
        await _Form.Validate();

        if (!_FormIsValid)
            return;

        if (_Email != _ConfirmEmail)
        {
            _Snackbar.ShowWarning("Email not match");
            return;
        }

        if (!await _DialogService.Confirm())
            return;

        _IsLoading = true;
        StateHasChanged();

        try
        {
            var baseApiUrl = await _BaseLocalService.GetBaseApiUrl();
            var res = await _UserAccountService.SendForgotPassword(new UserSendForgotPasswordRequest
            {
                Email = _Email
            }, baseApiUrl);

            if (res.Succeeded)
                _MudDialog.Close(DialogResult.Ok(_Email));
            else
                _Snackbar.ShowError($"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        _IsLoading = false;
        StateHasChanged();
    }
    #endregion
}
