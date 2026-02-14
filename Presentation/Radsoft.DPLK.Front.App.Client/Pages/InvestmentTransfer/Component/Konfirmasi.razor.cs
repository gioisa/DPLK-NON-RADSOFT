namespace Radsoft.DPLK.Front.App.Client.Pages.InvestmentTransfer.Component;

public partial class Konfirmasi : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && InvestmentTransferId != Guid.Empty)
        {
            await LoadData();
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Parameter]
    public Guid InvestmentTransferId { get; set; }
    
    [Inject]
    private IInvestmentTransferService _InvestmentTransferService { get; set; }
    [Inject]
    private IInvestmentTransferItemService _InvestmentTransferItemService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private NavigationManager Nav { get; set; }
    #endregion

    #region Element

    #endregion

    #region Field
    private bool _IsLoading = false;
    private bool IsExpandedPersonalInfo = true;
    
    // Data Investment Transfer
    private InvestmentTransferResponse _InvestmentTransferData = null;
    private List<InvestmentTransferItemResponse> _TransferItems = new();
    private List<TransferDataRow> _TransferList = new();
    private int _CurrentPage = 1;
    #endregion

    #region Method
    private async Task LoadData()
    {
        if (InvestmentTransferId == Guid.Empty)
            return;

        _IsLoading = true;
        StateHasChanged();

        try
        {
            // Load Investment Transfer
            var res = await _InvestmentTransferService.Get(InvestmentTransferId);
            if (res.Succeeded && res.Data != null)
            {
                _InvestmentTransferData = res.Data;
            }
            else
            {
                _Snackbar.ShowError($"Gagal memuat data: {res.GetErrorMessage()}");
                return;
            }

            // Load Investment Transfer Items
            var itemsRes = await _InvestmentTransferItemService.List(new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("investmenttransferid", InvestmentTransferId.ToString())
                }
            });

            if (itemsRes.Succeeded && itemsRes.List != null)
            {
                _TransferItems = itemsRes.List;
                _TransferList = _TransferItems.Select((item, index) => new TransferDataRow
                {
                    No = index + 1,
                    FundOut = item.FundName ?? "-",
                    FundIn = item.FundToName ?? "-",
                    Nominal = item.GrossAmount ?? 0,
                    Unit = item.Unit ?? 0,
                    UnitPerusahaan = item.EmployerUnit ?? 0
                }).ToList();
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data: {ex.Message}");
        }
        finally
        {
            _IsLoading = false;
            StateHasChanged();
        }
    }

    private void ToggleExpandPersonalInfo()
    {
        IsExpandedPersonalInfo = !IsExpandedPersonalInfo;
        StateHasChanged();
    }

    public async Task<bool> Submit()
    {
        if (InvestmentTransferId == Guid.Empty)
        {
            _Snackbar.ShowError("Investment Transfer ID tidak valid!");
            return false;
        }

        if (!await _DialogService.Confirm("Konfirmasi", "Apakah Anda yakin ingin submit pengalihan paket investasi ini? Setelah submit, data tidak dapat diubah lagi."))
        {
            return false;
        }

        _IsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _InvestmentTransferService.Submit(InvestmentTransferId);
            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Pengalihan paket investasi berhasil disubmit!");
                return true;
            }
            else
            {
                _Snackbar.ShowError($"Gagal submit: {res.GetErrorMessage()}");
                return false;
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat submit: {ex.Message}");
            return false;
        }
        finally
        {
            _IsLoading = false;
            StateHasChanged();
        }
    }
    #endregion
}

