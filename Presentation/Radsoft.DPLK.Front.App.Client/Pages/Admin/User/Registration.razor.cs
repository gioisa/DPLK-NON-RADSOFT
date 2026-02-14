namespace Radsoft.DPLK.Front.App.Client.Pages.Admin.User;

public partial class Registration : ComponentBase
{
    #region Override

    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IUserService _UserService { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<UserRegistrationResponse>> _Table;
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

    private async Task<GridData<TableRowWrapper<UserRegistrationResponse>>> GetDataTable(GridState<TableRowWrapper<UserRegistrationResponse>> state)
    {
        var result = new GridData<TableRowWrapper<UserRegistrationResponse>>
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
                param.Filter.Add(new FilterRequest("email", _FilterSearch));

            var res = await _UserService.ListRegistration(param);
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

    private async Task DoVerificationOrReject(Guid id, bool isVerified)
    {
        if (!await _DialogService.Confirm())
            return;

        _TableIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _UserService.RegistrationVerification(new UserRegistrationVerificationRequest
            {
                UserRegistrationId = id,
                IsVerified = isVerified
            });

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Proses Successfully");
                _ = _Table.ReloadServerData();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at VerificationOrReject :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at VerificationOrReject :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
