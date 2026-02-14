
using Radsoft.DPLK.Front.App.Client.Layout;
using Radsoft.DPLK.Front.App.Client.Pages.MappingFund.Component;
namespace Radsoft.DPLK.Front.App.Client.Pages.MappingFund;

public partial class Index : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ITokenService _TokenService { get; set; }
    [CascadingParameter]
    private MainContent _MainContent { get; set; }
    [Inject]
    private IMappingFundService _MappingFundService { get; set; }
    #endregion

    #region Field
    private string _ActiveTabName = "";
    private LoggedUserInfoModel _LoggedUser = null;
    private RenderFragment MappingComponent => GetMappingComponent();
    #endregion

    #region Method

    //Logic buat nentuin mapping component apa yang mau di render
    private RenderFragment GetMappingComponent()
    {
        if (_LoggedUser == null)
            return RenderInvalid;

        return _LoggedUser.ParticipantType switch
        {
            ParticipantType.Individu => GetIndividuComponent(),
            ParticipantType.Group => GetGroupComponent(),
            _ => RenderInvalid
        };
    }

    //Logic buat nentuin component apa yang mau di render
    private RenderFragment GetIndividuComponent()
    {
        if (!_LoggedUser.IsPic)
        {
            return RenderIndividu;
        }
        return RenderInvalid;
    }
    private RenderFragment GetGroupComponent()
    {
        if (_LoggedUser.IsPic)
        {
            return RenderPerusahaan;
        }
        else
        {
            return RenderMember;
        }
    }

    //Method buat render component
    private RenderFragment RenderIndividu => builder =>
    {
        _ActiveTabName = _LoggedUser.ParticipantName;
        builder.OpenComponent<Individu>(0);
        builder.CloseComponent();
    };

    private RenderFragment RenderPerusahaan => builder =>
    {
        _ActiveTabName = "Perusahaan";
        builder.OpenComponent<Perusahaan>(0);
        builder.CloseComponent();
    };
    private RenderFragment RenderMember => builder =>
    {
        _ActiveTabName = "Member";
        builder.OpenComponent<Member>(0);
        builder.CloseComponent();
    };
    private RenderFragment RenderInvalid => builder =>
    {
        builder.AddMarkupContent(0, "<p>Invalid mapping type</p>");
    };
    #endregion
}
