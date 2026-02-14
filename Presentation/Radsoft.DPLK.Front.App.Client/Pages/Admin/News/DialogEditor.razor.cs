namespace Radsoft.DPLK.Front.App.Client.Pages.Admin.News;

public partial class DialogEditor : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && DataEdit != null)
        {
            _Request.Title = DataEdit.Title;
            _Request.Content = DataEdit.Content;
            _Request.ExpiredAt = DataEdit.ExpiredAt;

            StateHasChanged();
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
    private INewsService _NewsService { get; set; }
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public NewsResponse DataEdit { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    #endregion

    #region Field
    private bool _DialogIsLoading;
    private bool _FormIsValid;

    private NewsRequest _Request = new();
    #endregion

    #region Method
    private async Task Save()
    {
        await _Form.Validate();

        if (!_FormIsValid)
        {
            _Snackbar.ShowWarning("Ada Beberapa Field Yang Belum Terisi!");
            return;
        }

        if (!await _DialogService.Confirm())
            return;

        _DialogIsLoading = true;
        StateHasChanged();
        try
        {
            StatusResponse res = null;
            if (DataEdit == null)
                res = await _NewsService.Add(_Request);
            else
                res = await _NewsService.Edit(DataEdit.Id, _Request);

            if (res != null && res.Succeeded)
                _MudDialog.Close(DialogResult.Ok(true));
            else if (res != null && !res.Succeeded)
                _Snackbar.ShowError($"Error While Request :: {res.GetErrorMessage()}");
            else if (res == null)
                _Snackbar.ShowError("Something Went Wrong! Response is Null!");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at Save :: {ex.Message}");
        }

        _DialogIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
