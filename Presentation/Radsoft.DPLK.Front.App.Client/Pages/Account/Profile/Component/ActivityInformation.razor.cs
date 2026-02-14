
namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Profile.Component;

public partial class ActivityInformation : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _ = GetData();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IUserService _UserService { get; set; }
    [Parameter]
    public ParticipantType ParticipantType { get; set; }
    [Parameter]
    public long CoreParticipantId { get; set; }
    [Parameter]
    public bool IsPic { get; set; }
    #endregion

    #region Field
    private bool _IsLoading;
    private GetUserActivityInformationResponse _Data = null;
    #endregion

    #region Method
    private async Task GetData()
    {
        _IsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _UserService.GetActivityInformation(ParticipantType, CoreParticipantId, IsPic);
            if (res.Succeeded)
            {
                _Data = res.Data;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Get Activity Information :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Get Activity Information :: {ex.Message}");
        }

        _IsLoading = false;
        StateHasChanged();
    }
    #endregion
}
