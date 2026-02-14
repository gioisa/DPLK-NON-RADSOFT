namespace Radsoft.DPLK.Front.App.Client.Layout.Shared.Component;

public partial class MasterValue : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && LoadDataAfterRender && ElementType != MasterValueElementType.AutoComplete)
        {
            _ = GetItems();
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    protected override async Task OnParametersSetAsync()
    {
        if (ElementType != MasterValueElementType.AutoComplete &&
            Value is not null &&
            (_SelectedItem is null || (_SelectedItem is not null && Value.Code != _SelectedItem.Code)) &&
            _Items.Count > 0)
        {
            if (Value.Id == Guid.Empty)
                _SelectedItem = _Items.Where(a => a.Code == Value.Code).FirstOrDefault();
            else
                _SelectedItem = _Items.Where(a => a.Id == Value.Id).FirstOrDefault();
        }
        else if (
            ElementType == MasterValueElementType.AutoComplete &&
            Value is not null &&
            (_SelectedItem is null || (_SelectedItem is not null && Value.Code != _SelectedItem.Code))
            )
        {
            _SelectedItem = Value;
        }
        
        await base.OnParametersSetAsync();
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IMasterValueService _MasterValueService { get; set; }
    [Parameter]
    public MasterValueType Type { get; set; }
    [Parameter]
    public MasterValueElementType ElementType { get; set; }
    [Parameter]
    public MasterValueReferenceModel Value { get; set; }
    [Parameter]
    public EventCallback<MasterValueReferenceModel> ValueChanged { get; set; }
    [Parameter]
    public EventCallback<MouseEventArgs> OnClearButtonClick { get; set; }
    [Parameter]
    public int Length { get; set; } = 10;
    [Parameter]
    public long? ParentId { get; set; }
    [Parameter]
    public string Label { get; set; } = null;
    [Parameter]
    public string Placeholder { get; set; } = null;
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
    public List<string> IncludeCode { get; set; } = [];
    [Parameter]
    public bool Clearable { get; set; } = true;
    [Parameter]
    public MasterValueReferenceModel FirstAdditionalItem { get; set; } = null;
    #endregion

    #region Field Element
    private MudSelect<MasterValueReferenceModel> _SelectElement;
    private MudRadioGroup<MasterValueReferenceModel> _RadioElement;
    private MudAutocomplete<MasterValueReferenceModel> _AutoCompleteElement;
    #endregion

    #region Field
    private bool _IsLoading;
    private MasterValueReferenceModel _SelectedItem = null;
    private List<MasterValueReferenceModel> _Items = [];
    #endregion

    #region Method
    private async Task GetItems()
    {
        _IsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _MasterValueService.ReferenceList(Type);
            if (res.Succeeded)
            {
                var data = res.List.Select(a => new MasterValueReferenceModel(a.Id, a.CoreId, a.Code, a.Value)).ToList();

                if (ExcludeCode.Count > 0)
                    _Items = [.. data.Where(_ => !ExcludeCode.Contains(_.Code))];
                else
                    _Items = data;

                if (IncludeCode.Count > 0)
                    _Items = [.. data.Where(_ => IncludeCode.Contains(_.Code))];
                else
                    _Items = data;

                if (FirstAdditionalItem is not null)
                    _Items.Insert(0, FirstAdditionalItem);

                if (Value is not null)
                {
                    if (Value.Id == Guid.Empty)
                        _SelectedItem = _Items.Where(a => a.Code == Value.Code).FirstOrDefault();
                    else
                        _SelectedItem = _Items.Where(a => a.Id == Value.Id).FirstOrDefault();
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetItems {Type} :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetItems {Type} :: {ex.Message}");
        }

        _IsLoading = false;
        StateHasChanged();
    }

    private async Task<IEnumerable<MasterValueReferenceModel>> SearchItems(string value, CancellationToken cancellationToken)
    {
        List<MasterValueReferenceModel> result = [];
        try
        {
            var res = await _MasterValueService.ReferenceList(type: Type, parentId: ParentId ?? null, search: value);
            if (res.Succeeded)
            {
                var data = res.List.Select(a => new MasterValueReferenceModel(a.Id, a.CoreId, a.Code, a.Value)).ToList();

                if (ExcludeCode.Count > 0)
                    data = [.. data.Where(_ => !ExcludeCode.Contains(_.Code))];

                if (FirstAdditionalItem != null)
                    data.Insert(0, FirstAdditionalItem);

                result = data;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetItems {Type} :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetItems {Type} :: {ex.Message}");
        }
        return result;
    }

    private async Task ElementValueChanged(MasterValueReferenceModel value)
    {
        _SelectedItem = value;
        await ValueChanged.InvokeAsync(_SelectedItem);
    }

    public async Task SetItem(MasterValueReferenceModel value)
    {
        if (_Items.Count == 0 && ElementType != MasterValueElementType.AutoComplete)
            await GetItems();

        if (value is not null)
        {
            if (value.Id == Guid.Empty)
                _SelectedItem = _Items.Where(a => a.Code == value.Code).FirstOrDefault();
            else
                _SelectedItem = _Items.Where(a => a.Id == value.Id).FirstOrDefault();

            await ValueChanged.InvokeAsync(_SelectedItem);
        }
    }

    public async Task Clear()
    {
        _SelectedItem = null;
        StateHasChanged();

        switch (ElementType)
        {
            case MasterValueElementType.Select:
                await _SelectElement.ClearAsync();
                break;
            case MasterValueElementType.Radio:
                break;
            case MasterValueElementType.AutoComplete:
                await _AutoCompleteElement.ClearAsync();
                break;
        }

        await ValueChanged.InvokeAsync(_SelectedItem);
    }

    public void ClearItem()
    {
        _Items = [];
        StateHasChanged();
    }
    #endregion
}
