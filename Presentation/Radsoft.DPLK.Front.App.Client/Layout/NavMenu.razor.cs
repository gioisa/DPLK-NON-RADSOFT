namespace Radsoft.DPLK.Front.App.Client.Layout;

public partial class NavMenu : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            await ReInitMenuStateElement();
            SetMenuActive();
        }

        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IJSRuntime _JS { get; set; }
    [Inject]
    private NavigationManager _NavManager { get; set; }
    [CascadingParameter]
    private MainContent _MainContent { get; set; }
    #endregion

    #region Field
    private string _CurrentPage = string.Empty;
    private List<string> _ParentPages = [];
    private LoggedUserInfoModel _LoggedUser = null;
    #endregion

    #region Additional Data
    private List<MenuModel> _Menus =
    [
        new("Home", "/"),
    ];

    private List<MenuModel> _MenuParticipant =
    [
        new("Portfolio", "Portfolio"),
        new("Riwayat Transaksi", "TransactionHistory"),
        new("Simulasi", "Simulation"),
        new("Pengelolaan Dana", "#", 
        [
            new("Penetapan Arahan Investasi", "MappingFund"),
            new("Pengajuan Pensiun", "PengajuanPensiun"),
            new("Pengalihan Paket Investasi", "InvestmentTransfer")
        ]),
    ];

    private List<MenuModel> _MenuAdmin =
    [
        new("Admin", "#",
        [
            new("User", "#",
            [
                new("Daftar User", "Admin/User/List"),
                new("Registrasi", "Admin/User/Registration")
            ]),
            new("Konfigurasi", "Admin/Configuration"),
            new("Berita", "Admin/News")
        ])
    ];
    #endregion

    #region Method
    private async Task ReInitMenuStateElement()
    {
        try
        {
            if (_LoggedUser is not null)
            {
                if (_LoggedUser.Role == UserRole.Participant)
                {
                    _Menus.AddRange(_MenuParticipant);

                    if (_LoggedUser.IsPic)
                        _Menus.Insert(3, new("Iuran", "Iuran"));

                }
                else if (_LoggedUser.Role == UserRole.Administrator)
                {
                    _Menus.AddRange(_MenuAdmin);
                }
            }

            StateHasChanged();

            await _JS.InvokeVoidAsync("eval", """
                KTMenu.createInstances();
            """);
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at ReInitMenuStateElement :: {ex.Message}");
        }
    }

    private void ResetMenu(List<MenuModel> menus)
    {
        foreach (var menu in menus)
        {
            menu.IsActive = false;

            if (menu.Items.Count > 0)
                ResetMenu(menu.Items);
        }
    }


    public void SetMenuActive()
    {
        var currentPage = _NavManager.ToBaseRelativePath(_NavManager.Uri);
        currentPage = string.IsNullOrEmpty(currentPage) ? "/" : currentPage;

        _CurrentPage = string.Empty;
        _ParentPages = [];

        ResetMenu(_Menus.ToList());

        SetMenuItemActive(_Menus.ToList(), [], currentPage, null, 1);

        StateHasChanged();

        _MainContent.SetTitlePage(_CurrentPage);
    }

    private void SetMenuItemActive(List<MenuModel> menus, List<MenuModel> parentMenus, string currentPage, MenuModel currentParent, int level)
    {
        foreach (var menu in menus)
        {
            if (menu.Navigation != "#" && currentPage.StartsWith(menu.Navigation))
            {
                if (level != 1 && !parentMenus.Any(a => a.Title == currentParent.Title))
                    parentMenus.Add(currentParent);

                _CurrentPage = menu.Title;
                menu.IsActive = true;

                foreach (var parentMenu in parentMenus)
                {
                    parentMenu.IsActive = true;
                    _ParentPages.Add(parentMenu.Title);
                }

                break;
            }
            else if (menu.Navigation != "#" && !currentPage.StartsWith(menu.Navigation))
            {
                parentMenus.Remove(currentParent);
            }

            if (menu.Items.Count > 0)
            {
                if (level == 1)
                    parentMenus = [];

                parentMenus.Add(menu);
                SetMenuItemActive(menu.Items, parentMenus, currentPage, menu, (level + 1));
            }
        }
    }
    #endregion
}
