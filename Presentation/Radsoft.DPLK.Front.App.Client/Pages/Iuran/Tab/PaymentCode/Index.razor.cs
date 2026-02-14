namespace Radsoft.DPLK.Front.App.Client.Pages.Iuran.Tab.PaymentCode;

public partial class Index : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (_MainContent._LoggedUser is null)
            {
                _MainContent.SetCallback(() =>
                {
                    _Table.ReloadServerData();
                });
            }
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
    private IGroupContributionPaymentCodeService _GroupContributionPaymentCodeService { get; set; }
    [CascadingParameter]
    private MainContent _MainContent { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<GroupContributionPaymentCodeResponse>> _Table;
    #endregion

    #region Field
    private bool _StatusCountIsLoading = false;
    private int _TotalDraft = 0;
    private int _TotalExpired = 0;
    private int _TotalActive = 0;
    private int _TotalData = 0;

    private string _FilterSearch = string.Empty;
    private DateRange _FilterDateRange = new(null, null);
    private FilterSelect _FilterStatusSelected = new("", "Semua");

    private bool _TableIsLoading = false;

    private List<GroupContributionPaymentCodeResponse> _SelectedItems = [];
    private bool _HeaderChecked;
    #endregion

    #region Additional Data
    private List<FilterSelect> _FilterStatusItems =
    [
        new FilterSelect("", "Semua"),
        new FilterSelect(StatusApproval.Draft.ToString(), StatusApproval.Draft.ToString()),
        new FilterSelect(StatusApproval.Expired.ToString(), "Kadaluwarsa"),
        new FilterSelect(StatusApproval.Active.ToString(), "Aktif")
    ];

    private Dictionary<StatusApproval, string> _CustomStatus = new()
    {
        [StatusApproval.Expired] = "Kode Kadaluwarsa",
        [StatusApproval.Active] = "Kode Aktif",
    };
    #endregion

    #region Method
    private void FilterDateRangeChanged(DateRange value)
    {
        _FilterDateRange = value;
        StateHasChanged();

        _Table.ReloadServerData();
    }

    private void HeaderCheckedChanged(bool value)
    {
        _HeaderChecked = value;

        var data = _Table.ServerItems
            .Where(a => a.IsChecked == !value && a.Data.Status == StatusApproval.Draft)
            .ToList();

        foreach (var item in data)
        {
            item.IsChecked = value;

            var obj = _SelectedItems.Where(a => a.Id == item.Data.Id).FirstOrDefault();
            if (obj is not null)
                _SelectedItems.Remove(obj);

            if (value)
                _SelectedItems.Add(item.Data);
        }

        StateHasChanged();
    }

    private void ItemCheckedChanged(TableRowWrapper<GroupContributionPaymentCodeResponse> item, bool value)
    {
        item.IsChecked = value;

        var obj = _SelectedItems.Where(a => a.Id == item.Data.Id).FirstOrDefault();
        if (obj is not null)
            _SelectedItems.Remove(obj);

        if (value)
            _SelectedItems.Add(item.Data);

        SetStateHeaderChecked();
    }

    private void SetStateHeaderChecked()
    {
        var data = _Table.ServerItems.Where(a => a.Data.Status == StatusApproval.Draft).ToList();
        var dataChecked = _SelectedItems.ToList();
        _HeaderChecked = data.All(a => dataChecked.Any(b => b.Id == a.Data.Id));
    }

    private void ResetDataChecked()
    {
        _SelectedItems.Clear();
        _HeaderChecked = false;

        var data = _Table.ServerItems.ToList();
        foreach (var item in data)
        {
            item.IsChecked = false;
        }

        StateHasChanged();
    }

    private async Task<GridData<TableRowWrapper<GroupContributionPaymentCodeResponse>>> GetDataTable(GridState<TableRowWrapper<GroupContributionPaymentCodeResponse>> state)
    {
        var result = new GridData<TableRowWrapper<GroupContributionPaymentCodeResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        if (_MainContent._LoggedUser is null)
            return result;

        _TableIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new("groupparticipantid", $"{_MainContent._LoggedUser.GroupParticipantId}"),
                    new("notstatus", StatusApproval.Rejected.ToString())
                ],
                Sort = state.SortDefinitions.GetColumnSort("createdat", SortTypeEnum.DESC)
            };

            if (_FilterStatusSelected is not null && !string.IsNullOrEmpty(_FilterStatusSelected.Key))
                req.Filter.Add(new("status", _FilterStatusSelected.Key));

            if (!string.IsNullOrEmpty(_FilterSearch))
                req.Filter.Add(new("paymentcode", _FilterSearch));

            var res = await _GroupContributionPaymentCodeService.List(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
                _TotalData = res.Count ?? 0;

                // re-set header checked
                var data = result.Items.Where(a => a.Data.Status == StatusApproval.Draft).ToList();
                var dataChecked = _SelectedItems.ToList();
                _HeaderChecked = data.All(a => dataChecked.Any(b => b.Id == a.Data.Id));

                // re-set item checked
                foreach (var item in result.Items)
                {
                    item.IsChecked = _SelectedItems.Any(a => a.Id == item.Data.Id);
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetDataTable :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTable :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();

        _ = GetCountStatus();

        return result;
    }

    private async Task GetCountStatus()
    {
        _TotalDraft = 0;
        _TotalExpired = 0;
        _TotalActive = 0;
        _StatusCountIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupContributionPaymentCodeService.GetCountStatus(_MainContent._LoggedUser.GroupParticipantId);
            if (res.Succeeded)
            {
                if (res.Data is not null && res.Data.Count > 0)
                {
                    if (res.Data.TryGetValue(StatusApproval.Draft.ToString(), out int valueDraft))
                        _TotalDraft = valueDraft;

                    if (res.Data.TryGetValue(StatusApproval.Expired.ToString(), out int valueExpired))
                        _TotalExpired = valueExpired;

                    if (res.Data.TryGetValue(StatusApproval.Active.ToString(), out int valueActive))
                        _TotalActive  = valueActive;
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetCountStatus :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetCountStatus :: {ex.Message}");
        }

        _StatusCountIsLoading = false;
        StateHasChanged();
    }

    private async Task AddData()
    {
        var dialogParameters = new DialogParameters
        {
            ["GroupParticipantId"] = _MainContent._LoggedUser.GroupParticipantId
        };
        var dialog = await _DialogService.ShowAsync<DialogEditor>("Tambah Kode Pembayaran", dialogParameters, DialogWidth.MD);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _Snackbar.ShowSuccess("Tambah Data Berhasil.");
            _ = _Table.ReloadServerData();
        }
    }

    private async Task EditData(GroupContributionPaymentCodeResponse data)
    {
        var dialogParameters = new DialogParameters
        {
            ["GroupParticipantId"] = _MainContent._LoggedUser.GroupParticipantId,
            ["DataEdit"] = data
        };
        var dialog = await _DialogService.ShowAsync<DialogEditor>("Ubah Kode Pembayaran", dialogParameters, DialogWidth.MD);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _Snackbar.ShowSuccess("Ubah Data Berhasil.");
            _ = _Table.ReloadServerData();
        }
    }

    private async Task SubmitAll()
    {
        if (!await _DialogService.Confirm())
            return;

        _TableIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupContributionPaymentCodeService.SubmitRange(new SubmitGroupContributionPaymentCodeRequest
            {
                Ids = [.. _SelectedItems.Select(a => a.Id)]
            });
            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Proses Berhasil.");
                _SelectedItems.Clear();
                _ = _Table.ReloadServerData();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();
    }

    private async Task DeleteAll()
    {
        if (!await _DialogService.Confirm())
            return;

        _TableIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupContributionPaymentCodeService.SoftDeleteRange(new SoftDeleteRangeGroupContributionPaymentCodeRequest
            {
                Ids = [.. _SelectedItems.Select(a => a.Id)]
            });
            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Proses Berhasil.");
                _SelectedItems.Clear();
                _ = _Table.ReloadServerData();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
