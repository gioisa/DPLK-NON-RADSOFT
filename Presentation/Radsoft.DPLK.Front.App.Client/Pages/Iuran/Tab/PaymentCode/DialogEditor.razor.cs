namespace Radsoft.DPLK.Front.App.Client.Pages.Iuran.Tab.PaymentCode;

public partial class DialogEditor : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (DataEdit is not null)
            {
                _RequestData.StartDate = DataEdit.StartDate;
                _RequestData.EndDate = DataEdit.EndDate;
                _RequestData.TotalGrossAmount = DataEdit.TotalGrossAmount;
                _PaymentCode = DataEdit.PaymentCode;
            }
            else
            {
                _RequestData.StartDate = DateTime.Now;
                _RequestData.EndDate = DateTime.Now.AddDays(7);
            }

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
    private IGroupContributionPaymentCodeService _GroupContributionPaymentCodeService { get; set; }
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public GroupContributionPaymentCodeResponse DataEdit { get; set; }
    [Parameter]
    public Guid GroupParticipantId { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    #endregion

    #region Field
    private bool _DialogIsLoading;
    private bool _FormIsValid;

    private GroupContributionPaymentCodeRequest _RequestData = new();
    private string _PaymentCode = string.Empty;
    #endregion

    #region Method
    private async Task Save(bool isDraft)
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
            _RequestData.GroupParticipantId = GroupParticipantId;
            _RequestData.IsDraft = isDraft;

            StatusResponse res = null;
            if (DataEdit is null)
                res = await _GroupContributionPaymentCodeService.Add(_RequestData);
            else
                res = await _GroupContributionPaymentCodeService.Edit(DataEdit.Id, _RequestData);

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
