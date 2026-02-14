namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Profile.Component;

public partial class Group : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _ = GetDetail();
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
    private IGroupParticipantService _GroupParticipantService { get; set; }
    [Inject]
    private IParticipantChangeRequestService _ParticipantChangeRequestService { get; set; }
    [CascadingParameter]
    private Index _Parent { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<GroupParticipantMemberResponse>> _MemberTable;
    #endregion

    #region Field
    private int _ActiveTabIndex = 0;
    private bool _InformationIsLoading;
    private bool _BodIsLoading;
    private bool _ShareholderIsLoading;
    //private bool _BeneficiaryIsLoading;
    private bool _PicIsLoading;
    private bool _MemberIsLoading;

    private GroupParticipantResponse _Info = null;
    private GroupParticipantAddressResponse _AddressIdentitas = null;
    private GroupParticipantAddressResponse _AddressKorespondensi = null;

    private int _TotalDataMember = 0;
    private string _FilterMemberSearch = string.Empty;
    private FilterSelect _FilterMemberStatusSelectedItem = new("", "Semua");
    private FilterSelect _FilterMemberParticipantStatusSelectedItem = new("", "Semua");

    private bool _MemberViewMode = false;
    private bool _UploadMode = false;
    private Guid _MemberId = Guid.Empty;
    private Guid _ParticipantChangeRequestId = Guid.Empty;
    #endregion

    #region Additional Data
    private List<FilterSelect> _FilterMemberStatusItems =
    [
        new("", "Semua"),
        new($"{StatusApproval.Active}", "Aktif"),
        new($"{StatusApproval.ProcessApprovalEdit}", "Dalam Proses Approval")

    ];

    private List<FilterSelect> _FilterMemberParticipantStatusItems =
    [
        new("", "Semua"),
        new($"{ParticipantStatus.NonActive}", "Non Aktif"),
        new($"{ParticipantStatus.Active}", "Aktif"),
        new($"{ParticipantStatus.Passive}", "Pasif"),
        new($"{ParticipantStatus.Retired}", "Pensiun"),
        new($"{ParticipantStatus.PassedAway}", "Meninggal"),
        new($"{ParticipantStatus.BenefitClaimed}", "Manfaat Habis")
    ];
    #endregion

    #region Method
    private async Task GetDetail()
    {
        _InformationIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupParticipantService.Detail(_Parent._MainContent._LoggedUser.GroupParticipantId);
            if (res.Succeeded)
            {
                _Info = res.Data.Info;
                _AddressIdentitas = res.Data.AddressIdentitas;
                _AddressKorespondensi = res.Data.AddressKorespondensi;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetDetail :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDetail :: {ex.Message}");
        }

        _InformationIsLoading = false;
        StateHasChanged();
    }

    private async Task<GridData<TableRowWrapper<GroupParticipantBodResponse>>> GetBodList(GridState<TableRowWrapper<GroupParticipantBodResponse>> state)
    {
        var result = new GridData<TableRowWrapper<GroupParticipantBodResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        _BodIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new("GroupParticipantId", _Parent._MainContent._LoggedUser.GroupParticipantId.ToString()),
                    new("isdeleted", "false")
                ],
                Sort = state.SortDefinitions.GetColumnSort("name", SortTypeEnum.ASC)
            };
            var res = await _GroupParticipantService.BodList(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetBodList :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetBodList :: {ex.Message}");
        }

        _BodIsLoading = false;
        StateHasChanged();

        return result;
    }

    private async Task<GridData<TableRowWrapper<GroupParticipantShareholderResponse>>> GetShareholderList(GridState<TableRowWrapper<GroupParticipantShareholderResponse>> state)
    {
        var result = new GridData<TableRowWrapper<GroupParticipantShareholderResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        _ShareholderIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new("GroupParticipantId", _Parent._MainContent._LoggedUser.GroupParticipantId.ToString()),
                    new("isdeleted", "false")
                ],
                Sort = state.SortDefinitions.GetColumnSort("name", SortTypeEnum.ASC)
            };
            var res = await _GroupParticipantService.ShareholderList(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetShareholderList :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetShareholderList :: {ex.Message}");
        }

        _ShareholderIsLoading = false;
        StateHasChanged();

        return result;
    }

    //private async Task<GridData<TableRowWrapper<GroupParticipantBeneficiaryResponse>>> GetBeneficiaryList(GridState<TableRowWrapper<GroupParticipantBeneficiaryResponse>> state)
    //{
    //    var result = new GridData<TableRowWrapper<GroupParticipantBeneficiaryResponse>>
    //    {
    //        Items = [],
    //        TotalItems = 0
    //    };

    //    _BeneficiaryIsLoading = true;
    //    StateHasChanged();

    //    try
    //    {
    //        var req = new ListRequest
    //        {
    //            Start = state.Page + 1,
    //            Length = state.PageSize,
    //            Filter =
    //            [
    //                new("GroupParticipantId", _Parent._MainContent._LoggedUser.GroupParticipantId.ToString()),
    //                new("isdeleted", "false")
    //            ],
    //            Sort = state.SortDefinitions.GetColumnSort("name", SortTypeEnum.ASC)
    //        };
    //        var res = await _GroupParticipantService.BeneficiaryList(req);
    //        if (res.Succeeded)
    //        {
    //            result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
    //            result.TotalItems = res.Count ?? 0;
    //        }
    //        else
    //            _Snackbar.ShowError($"Something went wrong while request at GetBeneficiaryList :: {res.GetErrorMessage()}");
    //    }
    //    catch (Exception ex)
    //    {
    //        _Snackbar.ShowError($"Something went wrong at GetBeneficiaryList :: {ex.Message}");
    //    }

    //    _BeneficiaryIsLoading = false;
    //    StateHasChanged();

    //    return result;
    //}

    private async Task<GridData<TableRowWrapper<GroupParticipantPicResponse>>> GetPicList(GridState<TableRowWrapper<GroupParticipantPicResponse>> state)
    {
        var result = new GridData<TableRowWrapper<GroupParticipantPicResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        _PicIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new("GroupParticipantId", _Parent._MainContent._LoggedUser.GroupParticipantId.ToString()),
                    new("isdeleted", "false")
                ],
                Sort = state.SortDefinitions.GetColumnSort("name", SortTypeEnum.ASC)
            };
            var res = await _GroupParticipantService.PicList(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetPicList :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetPicList :: {ex.Message}");
        }

        _PicIsLoading = false;
        StateHasChanged();

        return result;
    }

    private async Task<GridData<TableRowWrapper<GroupParticipantMemberResponse>>> GetMemberList(GridState<TableRowWrapper<GroupParticipantMemberResponse>> state)
    {
        var result = new GridData<TableRowWrapper<GroupParticipantMemberResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        _MemberIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new("GroupParticipantId", _Parent._MainContent._LoggedUser.GroupParticipantId.ToString()),
                    new("IsTerminated", "false")
                ],
                Sort = state.SortDefinitions.GetColumnSort("name", SortTypeEnum.ASC)
            };

            if (_FilterMemberStatusSelectedItem is not null && !string.IsNullOrEmpty(_FilterMemberStatusSelectedItem.Key))
                req.Filter.Add(new("status", _FilterMemberStatusSelectedItem.Key));

            if (_FilterMemberParticipantStatusSelectedItem is not null && !string.IsNullOrEmpty(_FilterMemberParticipantStatusSelectedItem.Key))
                req.Filter.Add(new("participantstatus", _FilterMemberParticipantStatusSelectedItem.Key));

            if (!string.IsNullOrEmpty(_FilterMemberSearch))
                req.Filter.Add(new("search", _FilterMemberSearch));

            var res = await _GroupParticipantService.MemberList(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetMemberList :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetMemberList :: {ex.Message}");
        }

        _MemberIsLoading = false;
        StateHasChanged();

        return result;
    }

    private void DetailMember(GroupParticipantMemberResponse data)
    {
        _MemberViewMode = true;
        _UploadMode = false;
        _MemberId = data.Id;
        StateHasChanged();
    }

    private void CancelDetailMember()
    {
        _Parent.SetFormMode(false);

        _MemberViewMode = false;
        _UploadMode = false;
        _MemberId = Guid.Empty;
        _ParticipantChangeRequestId = Guid.Empty;
        StateHasChanged();
    }

    private void AddMember()
    {
        _Parent.SetFormMode(true);

        _MemberViewMode = true;
        _UploadMode = false;
        _MemberId = Guid.Empty;
        _ParticipantChangeRequestId = Guid.Empty;
        StateHasChanged();
    }

    private void UploadMember()
    {
        _MemberViewMode = true;
        _UploadMode = true;
        StateHasChanged();
    }

    private void NeedApproval(Guid participantChangeRequestId)
    {
        _ParticipantChangeRequestId = participantChangeRequestId;
        StateHasChanged();
    }

    private async Task Approval(bool isApprove)
    {
        var dialog = await _DialogService.ShowAsync<DialogNotes>("Approval Notes", DialogWidth.SM);
        var dialogResult = await dialog.Result;
        if (dialogResult.Canceled)
            return;

        _Parent._MainContent.ShowLoading(true);

        try
        {
            var notes = (string)dialogResult.Data;
            var res = await _ParticipantChangeRequestService.Approval(new ApprovalParticipantChangeRequestRequest
            {
                Id = _ParticipantChangeRequestId,
                IsApprove = isApprove,
                NotesApproval = notes
            });

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Proses Berhasil");
                CancelDetailMember();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Approval :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Approval :: {ex.Message}");
        }

        _Parent._MainContent.ShowLoading(false);
    }
    #endregion
}
