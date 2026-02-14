using Radsoft.DPLK.Front.App.Client.Layout;

namespace Radsoft.DPLK.Front.App.Client.Pages.Admin.News;

public partial class Index : ComponentBase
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
    private INewsService _NewsService { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<NewsResponse>> _Table;
    #endregion

    #region Field
    private bool _TableIsLoading;
    private string _FilterSearch = string.Empty;
    #endregion

    #region Method
    private void FilterSearchKeyPress(KeyboardEventArgs args)
    {
        if (args != null && args.Key != null && _FilterSearch.Length > 2)
            _Table.ReloadServerData();
    }

    private async Task<GridData<TableRowWrapper<NewsResponse>>> GetDataTable(GridState<TableRowWrapper<NewsResponse>> state)
    {
        var result = new GridData<TableRowWrapper<NewsResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        _TableIsLoading = true;
        StateHasChanged();

        try
        {
            var param = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter = [],
                Sort = new SortRequest("CreatedAt", SortTypeEnum.DESC)
            };

            if (state.SortDefinitions.Count > 0)
            {
                var obj = state.SortDefinitions.FirstOrDefault();
                param.Sort = new SortRequest(obj.SortBy.Replace("Data.", ""), obj.Descending ? SortTypeEnum.DESC : SortTypeEnum.ASC);
            }

            if (!string.IsNullOrEmpty(_FilterSearch))
                param.Filter.Add(new FilterRequest("title", _FilterSearch));

            var res = await _NewsService.List(param);
            if (res.Succeeded)
            {
                result.Items = res.List.GenerateRowNumber(param.GetStartRowNumber()).ToList();
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTable :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();

        return result;
    }

    private async Task AddData()
    {
        var dialog = await _DialogService.ShowAsync<DialogEditor>($"Tambah Data", DialogWidth.SM);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _Snackbar.ShowSuccess("Add Data Berhasil!");
            _ = _Table.ReloadServerData();
        }
    }

    private async Task EditData(NewsResponse data)
    {
        var dialogParameters = new DialogParameters
            {
                { "DataEdit", data }
            };
        var dialog = await _DialogService.ShowAsync<DialogEditor>($"Ubah Data", dialogParameters, DialogWidth.SM);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _Snackbar.ShowSuccess("Ubah Data Berhasil!");
            _ = _Table.ReloadServerData();
        }
    }

    private async Task DeleteData(NewsResponse data)
    {
        if (!await _DialogService.Confirm())
            return;

        _TableIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _NewsService.Delete(data.Id);
            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Delete Data Berhasil!");
                _ = _Table.ReloadServerData();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at DeleteData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at DeleteData :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
