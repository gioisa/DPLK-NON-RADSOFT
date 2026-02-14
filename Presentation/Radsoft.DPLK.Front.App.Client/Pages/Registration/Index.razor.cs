
using Radsoft.DPLK.Front.App.Client.Pages.Registration.Component;

namespace Radsoft.DPLK.Front.App.Client.Pages.Registration;

public partial class Index : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await GetRegistrationInfo();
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
    #endregion

    #region Field Element
    private FormDataDiri _FormDataDiri;
    private FormRiskProfile _FormRiskProfile;
    private FormIuranPaketInvestasi _FormIuranPaketInvestasi;
    private FormUploadDokumen _FormUploadDokumen;
    #endregion

    #region Field Public
    public Guid ParticipantId = Guid.Empty;
    public Guid ParticipantAddressIdentitasId = Guid.Empty;
    public Guid ParticipantAddressKantorId = Guid.Empty;
    public Guid ParticipantAddressKorespondensiId = Guid.Empty;
    public Guid ParticipantInvestmentId = Guid.Empty;
    #endregion

    #region Field
    private int _ActiveTabIndex;
    private bool _IsLoading = false;

    private bool _ShowSubmitSuccess = false;
    #endregion

    #region Method
    public void ShowLoading(bool value)
    {
        _IsLoading = value;
        StateHasChanged();
    }

    private async Task GetRegistrationInfo()
    {
        ShowLoading(true);

        try
        {
            var res = await _ParticipantService.RegistrationInfo();
            if (res.Succeeded)
            {
                ParticipantId = res.Data?.ParticipantId ?? Guid.Empty;
                if (ParticipantId != Guid.Empty)
                {
                    if (res.Data.StatusParticipant == StatusApproval.Draft)
                    {
                        if (_FormDataDiri is not null)
                            await _FormDataDiri.GetData();
                    }
                    else if (res.Data.StatusParticipant == StatusApproval.ProcessApproval)
                        _ShowSubmitSuccess = true;
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetRegistrationInfo :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetRegistrationInfo :: {ex.Message}");
        }

        ShowLoading(false);
    }

    private async Task Save()
    {
        StatusResponse result = new();

        switch (_ActiveTabIndex)
        {
            case 0:
                result = await _FormDataDiri.Save();
                break;

            case 1:
                result = await _FormRiskProfile.Save();
                break;

            case 2:
                result = await _FormIuranPaketInvestasi.Save();
                break;

            case 3:
                result = await _FormUploadDokumen.Save();

                if (result.Succeeded)
                {
                    await Submit();
                    result.Succeeded = false;
                }
                break;
        }

        if (result.Succeeded)
        {
            _ActiveTabIndex++;
            StateHasChanged();
        }
    }

    private async Task Submit()
    {
        if (!await _DialogService.Confirm())
            return;

        ShowLoading(true);

        try
        {
            var res = await _ParticipantService.Submit();
            if (res.Succeeded)
                _ShowSubmitSuccess = true;
            else if (!res.Succeeded && res.Code != 500 && res.Code == 406)
            {
                var messages = JsonSerializer.Deserialize<List<string>>(res.Message);
                messages = [.. messages.Select(_ => $"<li>{_}</li>")];
                _ = _DialogService.ShowError(message: $"<ul style=\"margin-left: 14px; line-height: 2;list-style: disc !important;\">{(string.Join("", messages))}</ul>");
            }
            else if (!res.Succeeded && res.Code != 500 && res.Code != 406)
                _ = _DialogService.ShowWarning(message: res.GetErrorMessage());
            else if (!res.Succeeded && res.Code == 500)
                _ = _DialogService.ShowError(message: $"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        ShowLoading(false);
    }
    #endregion
}
