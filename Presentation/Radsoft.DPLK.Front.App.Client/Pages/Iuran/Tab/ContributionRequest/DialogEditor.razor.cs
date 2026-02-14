namespace Radsoft.DPLK.Front.App.Client.Pages.Iuran.Tab.ContributionRequest;

public class MemberContributionItem : GroupContributionMemberItemRequest
{
    public Guid Id { get; set; }
    public Guid GroupContributionId { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
}

public partial class DialogEditor : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await GetPaymentCodes();

            if (DataEdit is not null)
            {
                _ = GetPaymentCode();
                _ = GetCashRef();

                _RequestData.ContributionDate = DataEdit.ContributionDate;
                _RequestData.PaymentDate = DataEdit.PaymentDate;
                _ContributionTypeSelectedItem = DataEdit.ContributionType;
                _ContributionFeeTypeSelectedItem = DataEdit.ContributionFeeType;

                StateHasChanged();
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
    [Inject]
    private IGroupContributionService _GroupContributionService { get; set; }
    [Inject]
    private IGroupContributionMemberService _GroupContributionMemberService { get; set; }
    [Inject]
    private ICashRefService _CashRefService { get; set; }
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public Guid GroupParticipantId { get; set; }
    [Parameter]
    public long CoreProductId { get; set; }
    [Parameter]
    public GroupContributionResponse DataEdit { get; set; }
    #endregion

    #region Field Element
    private MudForm _FormHeader;
    private MudForm _FormMember;
    private MudForm _FormBankRef;
    private MudDataGrid<TableRowWrapper<MemberContributionItem>> _TableMember;
    #endregion

    #region Field
    private bool _DialogIsLoading;
    private bool _FormHeaderIsValid;
    private bool _FormMemberIsValid;
    private bool _FormBankRefIsValid;
    private bool _FormMemberIsLoading;

    private GroupContributionRequest _RequestData = new();
    private MasterValueReferenceModel _ContributionTypeSelectedItem = new("1");
    private MasterValueReferenceModel _ContributionFeeTypeSelectedItem = new("1");

    private decimal? _ContributionFee = null;
    private decimal? _ContributionFeePercent = null;
    private decimal? _RegistrationFee = null;

    private GroupContributionPaymentCodeResponse _PaymentCodeSelectedItem = null;
    private List<GroupContributionPaymentCodeResponse> _PaymentCodeItems = [];
    private bool _PaymentCodeIsLoading;

    private GroupParticipantMemberResponse _MemberSelected = null;
    private decimal? _GrossAmount = null;
    private decimal? _EmployerGrossAmount = null;
    private decimal? _NetAmount = null;
    private decimal? _EmployerNetAmount = null;

    private List<MemberContributionItem> _MemberContributionItems = [];
    private bool _TableMemberIsLoading;
    private List<MemberContributionItem> _MemberSelectedItems = [];
    private bool _MemberHeaderChecked;
    private MemberContributionItem _MemberSelectedItem = null;
    private bool _MemberEditMode;

    private CashRefResponse _CashRefSelectedItem = null;
    private bool _CashRefIsLoading;
    #endregion

    #region Method
    private async Task GetPaymentCodes()
    {
        _PaymentCodeIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new("groupparticipantid", GroupParticipantId.ToString()),
                    new("status", StatusApproval.Active.ToString())
                ],
                Sort = new("startdate", SortTypeEnum.DESC)
            };
            var res = await _GroupContributionPaymentCodeService.List(req);
            if (res.Succeeded)
            {
                _PaymentCodeItems = res.List;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetPaymentCodes :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetPaymentCodes :: {ex.Message}");
        }

        _PaymentCodeIsLoading = false;
        StateHasChanged();
    }

    private async Task GetPaymentCode()
    {
        _PaymentCodeIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupContributionPaymentCodeService.Get(DataEdit.GroupContributionPaymentCodeId ?? Guid.Empty);
            if (res.Succeeded)
            {
                _PaymentCodeSelectedItem = res.Data;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetPaymentCodes :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetPaymentCode :: {ex.Message}");
        }

        _PaymentCodeIsLoading = false;
        StateHasChanged();
    }

    private void ContributionTypeChanged(MasterValueReferenceModel value)
    {
        _RegistrationFee = null;
        _ContributionTypeSelectedItem = value;
        StateHasChanged();
    }

    private void ContributionFeeTypeChanged(MasterValueReferenceModel value)
    {
        _ContributionFee = null;
        _ContributionFeeTypeSelectedItem = value;

        StateHasChanged();
    }

    private void CalculateNetAmount()
    {
        try
        {
            _NetAmount = 0;
            _EmployerNetAmount = 0;
            _ContributionFeePercent = 0;

            if (_ContributionTypeSelectedItem.Code != "1")
            {
                _RegistrationFee = 0;
            }

            decimal contributionFee = _ContributionFee ?? 0M;
            decimal registrationFee = _RegistrationFee ?? 0M;
            decimal grossAmount = _GrossAmount ?? 0M;
            decimal employerGrossAmount = _EmployerGrossAmount ?? 0M;

            if (grossAmount > 0 && employerGrossAmount > 0)
            {
                var contributionFeeType = _ContributionFeeTypeSelectedItem.Code;

                decimal netAmount = 0M;
                decimal employerNetAmount = 0M;
                decimal contributionFeeAmount = contributionFee;

                if (contributionFeeType == "1")
                {
                    netAmount = grossAmount - ((grossAmount / (grossAmount + employerGrossAmount)) * (contributionFee + registrationFee));
                    employerNetAmount = employerGrossAmount - ((employerGrossAmount / (grossAmount + employerGrossAmount)) * (contributionFee + registrationFee));
                }
                else if (contributionFeeType == "2")
                {
                    decimal registrationFeeAmount = (grossAmount / (grossAmount + employerGrossAmount)) * registrationFee;
                    decimal employerRegistrationFeeAmount = (employerGrossAmount / (grossAmount + employerGrossAmount)) * registrationFee;

                    decimal contributionFeePercent = grossAmount * (contributionFee / 100);
                    decimal groupContributionFeePercent = employerGrossAmount * (contributionFee / 100);

                    contributionFeeAmount = contributionFeePercent + groupContributionFeePercent;

                    _ContributionFeePercent = contributionFeeAmount;

                    netAmount = (grossAmount - contributionFeePercent) - registrationFeeAmount;
                    employerNetAmount = (employerGrossAmount - groupContributionFeePercent) - employerRegistrationFeeAmount;
                }

                _NetAmount = Math.Round(netAmount, 4);
                _EmployerNetAmount = Math.Round(employerNetAmount, 4);
            }

            StateHasChanged();
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at CalculateNetAmount :: {ex.Message}");
        }
    }

    private async Task ShowDialogReferenceMember()
    {
        var dialogParam = new DialogParameters
        {
            ["Filters"] = new List<FilterRequest>
            {
                new("groupparticipantid", $"{GroupParticipantId}")
            }
        };
        var dialog = await _DialogService.ShowAsync<DialogParticipantMemberReference>("Pilih Member", dialogParam, DialogWidth.XL);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            OnClearReferenceMember();

            _MemberSelected = dialogResult.Data as GroupParticipantMemberResponse;

            StateHasChanged();
        }
    }

    private void OnClearReferenceMember()
    {
        _MemberSelected = null;
        _GrossAmount = null;
        _EmployerGrossAmount = null;
        _NetAmount = null;
        _EmployerNetAmount = null;
        StateHasChanged();
    }

    private async Task AddMember()
    {
        await _FormMember.Validate();
        if (!_FormMemberIsValid)
            return;

        if (!await _DialogService.Confirm())
            return;

        var contributionFeeType = _ContributionFeeTypeSelectedItem.Code;

        if (DataEdit is null)
        {
            if (_MemberEditMode)
            {
                _MemberContributionItems.Remove(_MemberSelectedItem);
                _MemberSelectedItem.GrossAmount = _GrossAmount;
                _MemberSelectedItem.EmployerGrossAmount = _EmployerGrossAmount;
                _MemberSelectedItem.ContributionFeeValue = contributionFeeType == "1" ? _ContributionFee : _ContributionFeePercent;
                _MemberSelectedItem.RegistrationFee = _RegistrationFee;
                _MemberSelectedItem.NetAmount = _NetAmount;
                _MemberSelectedItem.EmployerNetAmount = _EmployerNetAmount;
                _MemberContributionItems.Add(_MemberSelectedItem);

                CancelEditMember();
            }
            else
            {
                if (_MemberContributionItems.Any(a => a.GroupParticipantMemberId == _MemberSelected.Id))
                {
                    _Snackbar.ShowWarning($"Member '{_MemberSelected.Name}' sudah dipilih!");
                    return;
                }

                _MemberContributionItems.Add(new MemberContributionItem
                {
                    Id = Guid.Empty,
                    GroupContributionId = Guid.Empty,
                    GroupParticipantMemberId = _MemberSelected.Id,
                    Nip = _MemberSelected.Nip,
                    Name = _MemberSelected.Name,
                    GrossAmount = _GrossAmount,
                    EmployerGrossAmount = _EmployerGrossAmount,
                    ContributionFeeValue = contributionFeeType == "1" ? _ContributionFee : _ContributionFeePercent,
                    RegistrationFee = _RegistrationFee,
                    NetAmount = _NetAmount,
                    EmployerNetAmount = _EmployerNetAmount
                });

                OnClearReferenceMember();
            }
        }
        else
        {
            _FormMemberIsLoading = true;
            StateHasChanged();

            try
            {
                StatusResponse res = null;
                if (!_MemberEditMode)
                {
                    res = await _GroupContributionMemberService.Add(new GroupContributionMemberRequest
                    {
                        GroupContributionId = DataEdit.Id,
                        GroupParticipantMemberId = _MemberSelected.Id,
                        GrossAmount = _GrossAmount,
                        EmployerGrossAmount = _EmployerGrossAmount,
                        ContributionFeeValue = contributionFeeType == "1" ? _ContributionFee : _ContributionFeePercent,
                        RegistrationFee = _RegistrationFee,
                        NetAmount = _NetAmount,
                        EmployerNetAmount = _EmployerNetAmount
                    });

                    OnClearReferenceMember();
                }
                else
                {
                    res = await _GroupContributionMemberService.Edit(_MemberSelectedItem.Id, new GroupContributionMemberRequest
                    {
                        GroupContributionId = DataEdit.Id,
                        GroupParticipantMemberId = _MemberSelectedItem.GroupParticipantMemberId,
                        GrossAmount = _GrossAmount,
                        EmployerGrossAmount = _EmployerGrossAmount,
                        ContributionFeeValue = contributionFeeType == "1" ? _ContributionFee : _ContributionFeePercent,
                        RegistrationFee = _RegistrationFee,
                        NetAmount = _NetAmount,
                        EmployerNetAmount = _EmployerNetAmount
                    });

                    CancelEditMember();
                }

                if (res != null && res.Succeeded)
                    _Snackbar.ShowSuccess("Proses Berhasil.");
                else if (res != null && !res.Succeeded && res.Code != 500)
                    await _DialogService.ShowError(message: res.GetErrorMessage());
                else if (res != null && !res.Succeeded)
                    _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
                else if (res == null)
                    _Snackbar.ShowError("Something Went Wrong! Response is Null!");
            }
            catch (Exception ex)
            {
                _Snackbar.ShowError($"Something went wrong at Save Member :: {ex.Message}");
            }

            _FormMemberIsLoading = false;
            StateHasChanged();
        }

        _ = _TableMember.ReloadServerData();
    }

    private void EditMember(MemberContributionItem data)
    {
        _MemberSelectedItem = data;
        _GrossAmount = data.GrossAmount;
        _EmployerGrossAmount = data.EmployerGrossAmount;
        _NetAmount = data.NetAmount;
        _EmployerNetAmount = data.EmployerNetAmount;
        _MemberEditMode = true;
        StateHasChanged();
    }

    private void CancelEditMember()
    {
        _MemberSelectedItem = null;
        _GrossAmount = null;
        _EmployerGrossAmount = null;
        _NetAmount = null;
        _EmployerNetAmount = null;
        _MemberEditMode = false;
        StateHasChanged();
    }

    private async Task DeleteMember()
    {
        if (!await _DialogService.Confirm())
            return;

        if (DataEdit is null)
        {
            if (_MemberSelectedItems.Count > 0)
                _MemberContributionItems = [.. _MemberContributionItems.Where(a => !_MemberSelectedItems.Any(b => b.GroupParticipantMemberId == a.GroupParticipantMemberId))];
            else
                _MemberContributionItems.Clear();

            ResetDataMemberChecked();

            await _TableMember.ReloadServerData();
            StateHasChanged();
        }
        else
        {
            _DialogIsLoading = true;
            StateHasChanged();

            try
            {
                var res = await _GroupContributionMemberService.DeleteRange(new DeleteRangeGroupContributionMemberRequest
                {
                    GroupContributionId = DataEdit.Id,
                    Ids = [.. _MemberSelectedItems.Select(a => a.Id)]
                });

                if (res.Succeeded)
                {
                    _Snackbar.ShowSuccess($"Proses Berhasil");
                    ResetDataMemberChecked();
                    await _TableMember.ReloadServerData();
                }
            }
            catch (Exception ex)
            {
                _Snackbar.ShowError($"Something went wrong at Delete Member :: {ex.Message}");
            }

            _DialogIsLoading = false;
            StateHasChanged();
        }
    }

    private void MemberHeaderCheckedChanged(bool value)
    {
        _MemberHeaderChecked = value;

        var data = _TableMember.ServerItems
            .Where(a => a.IsChecked == !value)
            .ToList();

        foreach (var item in data)
        {
            item.IsChecked = value;

            var obj = _MemberSelectedItems.Where(a => a.GroupParticipantMemberId == item.Data.GroupParticipantMemberId).FirstOrDefault();
            if (obj is not null)
                _MemberSelectedItems.Remove(obj);

            if (value)
                _MemberSelectedItems.Add(item.Data);
        }

        StateHasChanged();
    }

    private void MemberItemCheckedChanged(TableRowWrapper<MemberContributionItem> item, bool value)
    {
        item.IsChecked = value;

        var obj = _MemberSelectedItems.Where(a => a.GroupParticipantMemberId == item.Data.GroupParticipantMemberId).FirstOrDefault();
        if (obj is not null)
            _MemberSelectedItems.Remove(obj);

        if (value)
            _MemberSelectedItems.Add(item.Data);

        SetStateMemberHeaderChecked();
    }

    private void SetStateMemberHeaderChecked()
    {
        var data = _TableMember.ServerItems.ToList();
        var dataChecked = _MemberSelectedItems.ToList();
        _MemberHeaderChecked = data.All(a => dataChecked.Any(b => b.GroupParticipantMemberId == a.Data.GroupParticipantMemberId));
    }

    private void ResetDataMemberChecked()
    {
        _MemberSelectedItems.Clear();
        _MemberHeaderChecked = false;

        var data = _TableMember.ServerItems.ToList();
        foreach (var item in data)
        {
            item.IsChecked = false;
        }

        StateHasChanged();
    }

    private async Task<GridData<TableRowWrapper<MemberContributionItem>>> GetDataTableMember(GridState<TableRowWrapper<MemberContributionItem>> state)
    {
        var result = new GridData<TableRowWrapper<MemberContributionItem>>
        {
            Items = [],
            TotalItems = 0
        };

        _TableMemberIsLoading = true;
        StateHasChanged();

        try
        {
            int startPage = state.Page + 1;

            if (DataEdit is null)
            {
                result.Items = [.. _MemberContributionItems
                    .Skip((startPage - 1) * state.PageSize)
                    .Take(state.PageSize)
                    .GenerateRowNumber(StaticMethod.GetStartRowNumber(startPage, state.PageSize))];
                result.TotalItems = _MemberContributionItems.Count;
            }
            else
            {
                var req = new ListRequest
                {
                    Start = startPage,
                    Length = state.Page,
                    Filter =
                    [
                        new("groupcontributionid", DataEdit.Id.ToString())
                    ],
                    Sort = state.SortDefinitions.GetColumnSort("name", SortTypeEnum.ASC)
                };
                var res = await _GroupContributionMemberService.List(req);
                if (res.Succeeded)
                {
                    result.Items = [.. res.List.Select(a => new MemberContributionItem
                    {
                        Id = a.Id,
                        GroupContributionId = a.GroupContributionId,
                        GroupParticipantMemberId = a.GroupParticipantMemberId,
                        Nip = a.Nip,
                        Name = a.Name,
                        EmployerGrossAmount = a.EmployerGrossAmount,
                        GrossAmount = a.GrossAmount,
                        ContributionFeeValue = a.ContributionFeeValue,
                        RegistrationFee = a.RegistrationFee,
                        EmployerNetAmount = a.EmployerNetAmount,
                        NetAmount = a.NetAmount
                    }).GenerateRowNumber(req.GetStartRowNumber())];
                    result.TotalItems = res.Count ?? 0;
                }
                else
                    _Snackbar.ShowError($"Something went wrong while request at GetDataTableMember :: {res.GetErrorMessage()}");
            }

            // re-set header checked
            var data = result.Items.ToList();
            var dataChecked = _MemberSelectedItems.ToList();
            _MemberHeaderChecked = data.All(a => dataChecked.Any(b => b.GroupParticipantMemberId == a.Data.GroupParticipantMemberId));

            // re-set item checked
            foreach (var item in result.Items)
            {
                item.IsChecked = _MemberSelectedItems.Any(a => a.GroupParticipantMemberId == item.Data.GroupParticipantMemberId);
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTableMember :: {ex.Message}");
        }

        _TableMemberIsLoading = false;
        StateHasChanged();

        return result;
    }

    private bool CheckTableIsNull()
    {
        if (_TableMember is null)
            return true;

        var table = _TableMember.ServerItems.ToList();
        return table.Count == 0;
    }

    private async Task UploadMember()
    {
        var dialogParameters = new DialogParameters
        {
            ["IsTemp"] = DataEdit is null,
            ["GroupContributionId"] = DataEdit?.Id ?? Guid.Empty,
            ["ContributionTypeCode"] = _ContributionTypeSelectedItem.Code,
            ["ContributionFeeTypeCode"] = _ContributionFeeTypeSelectedItem.Code,
            ["ContributionFeeValue"] = _ContributionFee,
            ["RegistrationFee"] = _RegistrationFee
        };
        var dialog = await _DialogService.ShowAsync<DialogUploadIuranMember>("Upload Iuran Member", dialogParameters, DialogWidth.SM);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            if (DataEdit is null)
            {
                var data = dialogResult.Data as List<UploadMemberGroupContributionMemberResponse>;

                _MemberContributionItems = [.. data.Select(a => new MemberContributionItem
                {
                    Id = Guid.Empty,
                    GroupContributionId = Guid.Empty,
                    GroupParticipantMemberId = a.GroupParticipantMemberId,
                    Nip = a.Nip,
                    Name = a.Name,
                    EmployerGrossAmount = a.EmployerGrossAmount,
                    GrossAmount = a.GrossAmount,
                    ContributionFeeValue = a.ContributionFeeValue,
                    RegistrationFee = a.RegistrationFee,
                    EmployerNetAmount = a.EmployerNetAmount,
                    NetAmount = a.NetAmount
                })];
            }

            await _TableMember.ReloadServerData();
            StateHasChanged();
        }
    }


    private async Task ShowDialogCashReference()
    {
        var dialog = await _DialogService.ShowAsync<DialogCashReference>("Pilih Bank Cash", DialogWidth.XL);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _CashRefSelectedItem = dialogResult.Data as CashRefResponse;
            StateHasChanged();
        }
    }

    private void OnClearCashReferecen()
    {
        _CashRefSelectedItem = null;
        StateHasChanged();
    }

    private async Task GetCashRef()
    {
        _CashRefIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _CashRefService.Get(DataEdit.CoreCashRefId ?? 0);
            if (res.Succeeded)
            {
                _CashRefSelectedItem = res.Data;
            }
            else
                _Snackbar.ShowError($"Something went while request at GetCashRef :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetCashRef :: {ex.Message}");
        }

        _CashRefIsLoading = false;
        StateHasChanged();
    }

    private async Task Save(bool isDraft)
    {
        await _FormHeader.Validate();
        await _FormBankRef.Validate();

        if (!_FormHeaderIsValid || !_FormBankRefIsValid)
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
            _RequestData.GroupContributionPaymentCodeId = _PaymentCodeSelectedItem.Id;
            _RequestData.CoreCashRefId = _CashRefSelectedItem.CoreCashRefId;
            _RequestData.GroupParticipantId = GroupParticipantId;
            _RequestData.ContributionTypeCode = _ContributionTypeSelectedItem.Code;
            _RequestData.ContributionFeeTypeCode = _ContributionFeeTypeSelectedItem.Code;
            _RequestData.CoreProductId = CoreProductId;
            _RequestData.IsDraft = isDraft;

            StatusResponse res = null;
            if (DataEdit is null)
            {
                //if (_MemberSelectedItems.Count > 0)
                //{
                //    _RequestData.Members = [.. _MemberSelectedItems.Select(a => new GroupContributionMemberItemRequest
                //    {
                //        GroupParticipantMemberId = a.GroupParticipantMemberId,
                //        EmployerGrossAmount = a.EmployerGrossAmount,
                //        GrossAmount = a.GrossAmount,
                //        ContributionFeeValue = a.ContributionFeeValue,
                //        RegistrationFee = a.RegistrationFee,
                //        EmployerNetAmount = a.EmployerNetAmount,
                //        NetAmount = a.NetAmount
                //    })];
                //}
                //else
                //{
                //}

                _RequestData.Members = [.. _MemberContributionItems.Select(a => new GroupContributionMemberItemRequest
                {
                    GroupParticipantMemberId = a.GroupParticipantMemberId,
                    EmployerGrossAmount = a.EmployerGrossAmount,
                    GrossAmount = a.GrossAmount,
                    ContributionFeeValue = a.ContributionFeeValue,
                    RegistrationFee = a.RegistrationFee,
                    EmployerNetAmount = a.EmployerNetAmount,
                    NetAmount = a.NetAmount
                })];

                res = await _GroupContributionService.Add(_RequestData);
            }
            else
                res = await _GroupContributionService.Edit(DataEdit.Id, _RequestData);

            if (res is not null && res.Succeeded)
                _MudDialog.Close(DialogResult.Ok(true));
            else if (res is not null && !res.Succeeded)
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
            else if (res is null)
                _Snackbar.ShowError("Something Went Wrong! Response is Null!");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Save :: {ex.Message}");
        }

        _DialogIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
