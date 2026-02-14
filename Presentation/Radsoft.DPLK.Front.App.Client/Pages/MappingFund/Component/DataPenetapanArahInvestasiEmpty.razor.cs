using Microsoft.AspNetCore.Components.Routing;

namespace Radsoft.DPLK.Front.App.Client.Pages.MappingFund.Component;

public partial class DataPenetapanArahInvestasiEmpty : ComponentBase
{
     #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            SetMessage();
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion


    #region Inject, Cascading, Parameter
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject] 
    NavigationManager Nav { get; set; }
    #endregion


    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    private string _TitleText = "";
    private string _MessageText = "";
    private string _ButtonClass = "";
    #endregion


    #region Method

    private void NavigateToAddIndividu()
    {
        Nav.NavigateTo("/MappingFund/Add");
    }

    private void SetMessage()
    {
        switch (_LoggedUser.ParticipantType) {
            case ParticipantType.Individu:
                _TitleText = "Belum Ada Data Penetapan Arah Investasi";
                _MessageText = "Anda belum memiliki data Penetapan Investasi yang diajukan. Jika Anda ingin membuat penetapan arah investasi, silakan klik tombol di bawah ini.";
                _ButtonClass = "d-block";
                break;
            case ParticipantType.Group:
                if (_LoggedUser.IsPic)
                {
                    _TitleText = "Belum Ada Data Penetapan Arah Investasi";
                    _MessageText = "Perusahaan Anda belum memiliki data Penetapan Investasi yang diajukan. Jika Anda ingin membuat penetapan arah investasi, silakan klik tombol di bawah ini.";
                    _ButtonClass = "d-block";
                }
                else
                {
                    _TitleText = "Belum Ada Data Penetapan Arah Investasi";
                    _MessageText = "PIC pada perusahaan Anda belum memiliki data Penetapan Arah Investasi yang diajukan. Silakan hubungi PIC untuk membuat penetapan arah investasi.";
                    _ButtonClass = "d-none";
                }
                break;
        }
    }

    #endregion
}
