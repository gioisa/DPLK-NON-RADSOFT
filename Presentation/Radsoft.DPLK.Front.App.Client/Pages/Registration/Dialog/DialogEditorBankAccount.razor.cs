
namespace Radsoft.DPLK.Front.App.Client.Pages.Registration.Dialog;

public partial class DialogEditorBankAccount : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && DataEdit != null)
        {
            _RequestData.AccountName = DataEdit.AccountName;
            _RequestData.AccountNumber = DataEdit.AccountNumber;
            _ = _BankElement.SetItem(DataEdit.CoreBankId ?? 0);
            _ = _BankBranchElement.SetItem(DataEdit.CoreBankId ?? 0, DataEdit.CoreBankBranchId ?? 0);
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
    private IParticipantService _ParticipantService { get; set; }
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public Guid ParticipantId { get; set; }
    [Parameter]
    public ParticipantBankAccountResponse DataEdit { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    private Bank _BankElement;
    private BankBranch _BankBranchElement;
    #endregion

    #region Field
    private bool _FormIsValid;
    private bool _DialogIsLoading;

    private ParticipantBankAccountRequest _RequestData = new();
    private BankResponse _BankSelectedItem = null;
    private BankBranchResponse _BankBranchSelectedItem = null;
    #endregion

    #region Method
    private IMask MaskNomor()
    {
        return new PatternMask("0000 0000 0000 0000 0000")
        {
            CleanDelimiters = true
        };
    }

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
            _RequestData.ParticipantId = ParticipantId;
            _RequestData.BankId = _BankSelectedItem.CoreBankId;
            _RequestData.BankBranchId = _BankBranchSelectedItem.CoreBankBranchId;

            StatusResponse res = null;
            if (DataEdit == null)
                res = await _ParticipantService.BankAccountAdd(_RequestData);
            else
                res = await _ParticipantService.BankAccountEdit(DataEdit.Id, _RequestData);

            if (res != null && res.Succeeded)
                _MudDialog.Close(DialogResult.Ok(true));
            else if (res != null && !res.Succeeded)
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
            else if (res == null)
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
