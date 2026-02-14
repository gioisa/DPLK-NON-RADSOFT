using Microsoft.AspNetCore.Components.Forms;
using Radsoft.DPLK.Front.App.Client.Pages.Registration.Dialog;

namespace Radsoft.DPLK.Front.App.Client.Pages.Registration.Component;

public partial class FormIuranPaketInvestasi : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (_Parent.ParticipantId != Guid.Empty)
            {
                _ = GetData();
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
    private IParticipantService _ParticipantService { get; set; }
    [CascadingParameter]
    private Index _Parent { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    private MasterValue _SourceOfFundElement;
    private MasterValue _GrossIncomeElement;
    private MasterValue _InvestmentPurposeElement;
    private MasterValue _PremiumPaymentFreqElement;
    #endregion

    #region Field
    private bool _FormIsValid;

    private ParticipantInvestmentRequest _InvestmentRequest = new();
    private MasterValueReferenceModel _SourceOfFundSelectedItem = null;
    private MasterValueReferenceModel _GrossIncomeSelectedItem = null;
    private MasterValueReferenceModel _InvestmentPurposeSelectedItem = null;
    private MasterValueReferenceModel _PremiumPaymentFreqSelectedItem = null;

    private bool _TableBankIsLoading = false;
    private MudDataGrid<TableRowWrapper<ParticipantBankAccountResponse>> _TableBank;
    #endregion

    #region Method
    private async Task<GridData<TableRowWrapper<ParticipantBankAccountResponse>>> GetDataTableBank(GridState<TableRowWrapper<ParticipantBankAccountResponse>> state)
    {
        var result = new GridData<TableRowWrapper<ParticipantBankAccountResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        _TableBankIsLoading = true;
        StateHasChanged();

        try
        {
            var param = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new FilterRequest("ParticipantId", _Parent.ParticipantId.ToString())
                ],
                Sort = new SortRequest("CreatedAt", SortTypeEnum.DESC)
            };

            if (state.SortDefinitions.Count > 0)
            {
                var obj = state.SortDefinitions.FirstOrDefault();
                param.Sort = new SortRequest(obj.SortBy.Replace("Data.", ""), obj.Descending ? SortTypeEnum.DESC : SortTypeEnum.ASC);
            }

            var res = await _ParticipantService.BankAccountList(param);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(param.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTableBank :: {ex.Message}");
        }

        _TableBankIsLoading = false;
        StateHasChanged();

        return result;
    }

    private async Task AddDataBank()
    {
        var paramDialog = new DialogParameters
        {
            { "ParticipantId", _Parent.ParticipantId }
        };

        var dialog = await _DialogService.ShowAsync<DialogEditorBankAccount>("Tambah Data Bank Account", paramDialog, DialogWidth.SM);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _Snackbar.ShowSuccess("Tambah Data Berhasil!");
            _ = _TableBank.ReloadServerData();
        }
    }

    private async Task EditDataBank(ParticipantBankAccountResponse data)
    {
        var paramDialog = new DialogParameters
        {
            { "ParticipantId", _Parent.ParticipantId },
            { "DataEdit", data }
        };

        var dialog = await _DialogService.ShowAsync<DialogEditorBankAccount>("Ubah Data Bank Account", paramDialog, DialogWidth.SM);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _Snackbar.ShowSuccess("Ubah Data Berhasil!");
            _ = _TableBank.ReloadServerData();
        }
    }

    private async Task DeleteDataBank(ParticipantBankAccountResponse data)
    {
        if (!await _DialogService.Confirm())
            return;

        _TableBankIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _ParticipantService.BankAccountDelete(data.Id);
            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Delete Data Berhasil!");
                _ = _TableBank.ReloadServerData();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at DeleteDataBank :: {ex.Message}");
        }

        _TableBankIsLoading = false;
        StateHasChanged();
    }

    private async Task GetData()
    {
        _Parent.ShowLoading(true);

        try
        {
            var param = new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("ParticipantId", _Parent.ParticipantId.ToString())
                ],
                Sort = new SortRequest("ParticipantId", SortTypeEnum.DESC)
            };

            var res = await _ParticipantService.InvestmentList(param);
            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();
                if (obj != null)
                {
                    _Parent.ParticipantInvestmentId = obj.Id;

                    _InvestmentRequest.SourceOfFundOther = obj.SourceOfFundOther;
                    _InvestmentRequest.InvestmentPurposeOther = obj.InvestmentPurposeOther;
                    _InvestmentRequest.PensionAge = obj.PensionAge;
                    _InvestmentRequest.Premium = obj.Premium;

                    _ = _SourceOfFundElement.SetItem(obj.SourceOfFund);
                    _ = _GrossIncomeElement.SetItem(obj.GrossIncome);
                    _ = _InvestmentPurposeElement.SetItem(obj.InvestmentPurpose);
                    _ = _PremiumPaymentFreqElement.SetItem(obj.PremiumPaymentFreq);
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _Parent.ShowLoading(false);
    }

    public async Task<StatusResponse> Save()
    {
        StatusResponse result = new();
        List<string> validateResult = [];

        await _Form.Validate();
        if (!_FormIsValid)
            validateResult.Add("Ada Beberapa Field Yang Belum Terisi!");

        if (_InvestmentRequest.Premium < 100000)
            validateResult.Add("Iuran Peserta Tidak Boleh Kurang Dari Rp.100.000,- (Seratus Ribu Rupiah)!");

        if (_InvestmentRequest.PensionAge < 55)
            validateResult.Add("Berdasarkan Peraturan POJK Usia Pensiun Minimal Harus 55 Tahun!");

        if (validateResult.Any())
        {
            var messages = validateResult.Select(_ => $"<li>{_}</li>").ToList();
            await _DialogService.ShowError(message: $@"<ul style=""margin-left: 14px; line-height: 2;list-style: disc !important;"">{(string.Join("", messages))}</ul>");
            return result;
        }


        if (!await _DialogService.Confirm())
            return result;

        _Parent.ShowLoading(true);

        try
        {
            _InvestmentRequest.ParticipantId = _Parent.ParticipantId;
            _InvestmentRequest.SourceOfFundCode = _SourceOfFundSelectedItem.Code;
            _InvestmentRequest.GrossIncomeCode = _GrossIncomeSelectedItem.Code;
            _InvestmentRequest.InvestmentPurposeCode = _InvestmentPurposeSelectedItem.Code;
            _InvestmentRequest.PremiumPaymentFreqCode = _PremiumPaymentFreqSelectedItem.Code;

            ObjectResponse<Guid> res = null;
            if (_Parent.ParticipantInvestmentId == Guid.Empty)
                res = await _ParticipantService.InvestmentAdd(_InvestmentRequest);
            else
                res = await _ParticipantService.InvestmentEdit(_Parent.ParticipantInvestmentId, _InvestmentRequest);

            if (res != null && res.Succeeded)
            {
                _Snackbar.ShowSuccess($"{(_Parent.ParticipantInvestmentId == Guid.Empty ? "Tambah" : "Ubah")} Berhasil.");
                _Parent.ParticipantInvestmentId = res.Data;

                result = res;
            }
            else if (res != null && !res.Succeeded)
                _Snackbar.ShowError($"Something went wrong while request at Save :: {res.GetErrorMessage()}");
            else if (res == null)
                _Snackbar.ShowError("Something Went Wrong! Response is Null!");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Save :: {ex.Message}");
        }

        _Parent.ShowLoading(false);

        return result;
    }
    #endregion
}
