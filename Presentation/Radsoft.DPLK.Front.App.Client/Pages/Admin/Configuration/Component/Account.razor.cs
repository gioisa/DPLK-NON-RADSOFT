namespace Radsoft.DPLK.Front.App.Client.Pages.Admin.Configuration.Component;

public partial class Account : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _ = GetData();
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
    private IConfigService _ConfigService { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    #endregion

    #region Field
    private bool _FormIsValid;
    private bool _FormIsLoading;

    private SettingConfig _Data = new();
    #endregion

    #region Method
    private async Task GetData()
    {
        _FormIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _ConfigService.GetConfigSetting();
            if (res.Succeeded)
            {
                _Data = res.Data;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _FormIsLoading = false;
        StateHasChanged();
    }

    private async Task SaveData()
    {
        await _Form.Validate();

        if (!_FormIsValid)
        {
            _Snackbar.ShowWarning("Ada Beberapa Field Yang Belum Terisi!");
            return;
        }

        if (!await _DialogService.Confirm())
            return;

        _FormIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _ConfigService.SaveConfigSetting(_Data);
            if (res.Succeeded)
                _Snackbar.ShowSuccess("Proses Berhasil");
            else
                _Snackbar.ShowError($"Something went wrong while request at SaveData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at SaveData :: {ex.Message}");
        }

        _FormIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
