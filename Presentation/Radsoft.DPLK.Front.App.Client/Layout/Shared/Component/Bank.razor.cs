namespace Radsoft.DPLK.Front.App.Client.Layout.Shared.Component;

public partial class Bank : ComponentBase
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
    private IBankService _BankService { get; set; }
    [Parameter]
    public BankResponse Value { get; set; }
    [Parameter]
    public EventCallback<BankResponse> ValueChanged { get; set; }
    [Parameter]
    public EventCallback<MouseEventArgs> OnClearButtonClick { get; set; }
    [Parameter]
    public int Length { get; set; } = 10;
    [Parameter]
    public string Label { get; set; } = null;
    [Parameter]
    public string Placeholder { get; set; } = "Pilih atau Cari Data";
    [Parameter]
    public string Class { get; set; } = null;
    [Parameter]
    public string WrapperClass { get; set; } = null;
    [Parameter]
    public bool Required { get; set; } = true;
    [Parameter]
    public bool Disabled { get; set; } = false;
    [Parameter]
    public bool LoadDataAfterRender { get; set; } = true;
    [Parameter]
    public List<string> ExcludeCode { get; set; } = [];
    [Parameter]
    public bool Clearable { get; set; } = true;
    #endregion

    #region Field Element
    private MudAutocomplete<BankResponse> _Element;
    #endregion

    #region Field
    private bool _IsLoading;
    #endregion

    #region Method
    private async Task<IEnumerable<BankResponse>> GetItems(string value, CancellationToken cancellationToken)
    {
        List<BankResponse> result = [];
        try
        {
            var res = await _BankService.List(search: value);
            if (res.Succeeded)
                result = res.List;
            else
                _Snackbar.ShowError($"Something went wrong while request at GetItems :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetItems :: {ex.Message}");
        }
        return result;
    }

    public async Task SetItem(long coreBankId)
    {
        _IsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _BankService.List(coreBankId: coreBankId);
            if (res.Succeeded)
            {
                Value = res.List.FirstOrDefault();
                await ValueChanged.InvokeAsync(Value);
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at SetItem :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at SetItem :: {ex.Message}");
        }

        _IsLoading = false;
        StateHasChanged();
    }

    public async Task Validate() => await _Element.Validate();

    public void ResetValidation() => _Element.ResetValidation();

    public async Task Clear()
    {
        Value = null;
        await ValueChanged.InvokeAsync(Value);
        StateHasChanged();
    }
    #endregion
}
