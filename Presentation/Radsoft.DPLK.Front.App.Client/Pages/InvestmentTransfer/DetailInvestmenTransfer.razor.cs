using Microsoft.AspNetCore.Components.Forms;

namespace Radsoft.DPLK.Front.App.Client.Pages.InvestmentTransfer;

public class FundItem
{
    public int No { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Currency { get; set; }
    public string Risk { get; set; }
    public decimal Percentage { get; set; }
}

public partial class DetailInvestmenTransfer : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await LoadData();
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IInvestmentTransferService _InvestmentTransferService { get; set; }
    [Inject]
    private IInvestmentTransferItemService _InvestmentTransferItemService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private NavigationManager Nav { get; set; }
    [Parameter]
    public string DocumentNumber { get; set; }
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    private bool _IsLoading = false;

    private bool _IsMemberMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic;
    private bool _IsCompanyMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic;
    private bool _IsIndividuMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Individu;

    private bool IsExpanded = true;
    private bool IsExpandedPersonalInfo = true;
    private bool IsExpandedDocument = true;
    private List<FundItem> _FundList = new();

    public class DocumentItem
    {
        public int No { get; set; }
        public string Name { get; set; }
        public List<string> Files { get; set; } = new();
    }

    private List<DocumentItem> _DocumentList = new();

    private decimal TotalPercentage => _FundList?.Sum(x => x.Percentage) ?? 0;

    private string _PersonalInfoName = "Dewi Maharani";
    private string _PersonalInfoMembershipNumber = "ID00000001234";
    private string _PersonalInfoGender = "Perempuan";
    private string _PersonalInfoRetirementAge = "55 Tahun";
    private string _PersonalInfoBirthDate = "10 January 2006";
    private string _PersonalInfoBirthPlace = "Jakarta";
    private string _PersonalInfoBirthProvince = "DKI Jakarta";
    private string _PersonalInfoNIK = "6516551261651";
    private string _PersonalInfoEmail = "aaa@asadas.com";
    private string _PersonalInfoAddress = "Jl. Sudirman No. 123, Gedung Plaza Indonesia, Kebon Melati, Tanah Abang, Jakarta Pusat";
    private string _PersonalInfoRT = "002";
    private string _PersonalInfoRW = "001";
    private string _PersonalInfoPostalCode = "10220";
    private string _PersonalInfoKelurahan = "Kebon Melati";
    private string _PersonalInfoKecamatan = "Tanah Abang";
    private string _PersonalInfoCity = "Jakarta Pusat";
    private string _PersonalInfoProvince = "DKI Jakarta";
    private string _PersonalInfoPhone = "081234567890";
    private string _PersonalInfoHomePhone = "021-12345678";
    #endregion

    #region Method
    private async Task LoadData()
    {
        if (string.IsNullOrEmpty(DocumentNumber))
        {
            _Snackbar.ShowError("Nomor dokumen tidak valid!");
            Nav.NavigateTo("/InvestmentTransfer");
            return;
        }

        _IsLoading = true;
        StateHasChanged();

        try
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            
            // Load Investment Transfer berdasarkan DocumentNo
            var listRes = await _InvestmentTransferService.List(new ListRequest
            {
                Start = 1,
                Length = 1,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("documentno", DocumentNumber)
                }
            });

            if (!listRes.Succeeded || listRes.List == null || listRes.List.Count == 0)
            {
                _Snackbar.ShowError("Data tidak ditemukan!");
                Nav.NavigateTo("/InvestmentTransfer");
                return;
            }

            var investmentTransfer = listRes.List.First();
            var investmentTransferId = investmentTransfer.Id;

            // Load Investment Transfer Items
            var itemsRes = await _InvestmentTransferItemService.List(new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("investmenttransferid", investmentTransferId.ToString())
                }
            });

            if (itemsRes.Succeeded && itemsRes.List != null)
            {
                _FundList = itemsRes.List.Select((item, index) => new FundItem
                {
                    No = index + 1,
                    Name = item.FundToName ?? "-",
                    Description = $"Dari {item.FundName ?? "-"}",
                    Currency = "IDR", // Default, bisa disesuaikan jika ada di response
                    Risk = "-", // Default, bisa disesuaikan jika ada di response
                    Percentage = 0 // Bisa dihitung jika diperlukan
                }).ToList();
            }

            // Load data personal info dari InvestmentTransfer
            _PersonalInfoName = investmentTransfer.Name ?? "-";
            _PersonalInfoMembershipNumber = investmentTransfer.ParticipantDocumentNo ?? "-";
            _PersonalInfoGender = investmentTransfer.Gender?.Value ?? "-";
            _PersonalInfoRetirementAge = "-"; // Tidak ada di InvestmentTransfer
            _PersonalInfoBirthDate = investmentTransfer.DateOfBirth?.ToString("dd MMMM yyyy") ?? "-";
            _PersonalInfoBirthPlace = investmentTransfer.PlaceOfBirth ?? "-";
            _PersonalInfoBirthProvince = investmentTransfer.PlaceOfBirthProvince?.Value ?? "-";
            _PersonalInfoNIK = investmentTransfer.IdCardNumber ?? "-";
            _PersonalInfoEmail = investmentTransfer.Email ?? "-";
            
            // Alamat
            var addressParts = new List<string>();
            if (!string.IsNullOrEmpty(investmentTransfer.AddressLine1))
                addressParts.Add(investmentTransfer.AddressLine1);
            if (!string.IsNullOrEmpty(investmentTransfer.AddressLine2))
                addressParts.Add(investmentTransfer.AddressLine2);
            if (!string.IsNullOrEmpty(investmentTransfer.AddressLine3))
                addressParts.Add(investmentTransfer.AddressLine3);
            _PersonalInfoAddress = string.Join(", ", addressParts);
            
            _PersonalInfoRT = investmentTransfer.Rt ?? "-";
            _PersonalInfoRW = investmentTransfer.Rw ?? "-";
            _PersonalInfoPostalCode = investmentTransfer.ZipCode ?? "-";
            _PersonalInfoKelurahan = investmentTransfer.UrbanVillage?.Value ?? "-";
            _PersonalInfoKecamatan = investmentTransfer.District?.Value ?? "-";
            _PersonalInfoCity = investmentTransfer.Municipal?.Value ?? "-";
            _PersonalInfoProvince = investmentTransfer.Province?.Value ?? "-";
            _PersonalInfoPhone = investmentTransfer.MobilePhone ?? "-";
            _PersonalInfoHomePhone = "-"; // Tidak ada di InvestmentTransfer

            // Load dokumen (jika ada endpoint untuk load dokumen berdasarkan InvestmentTransferId)
            _DocumentList = new List<DocumentItem>
            {
                new DocumentItem { No = 1, Name = "Formulir Pengalihan Paket Investasi" },
                new DocumentItem { No = 2, Name = "Kartu Peserta Asli" },
                new DocumentItem { No = 3, Name = "Kartu Identitas (KTP, Pasport, atau SIM)" },
                new DocumentItem { No = 4, Name = "Salinan Kartu Keluarga" },
                new DocumentItem { No = 5, Name = "Salinan Nomor Rekening" },
                new DocumentItem { No = 6, Name = "Salinan NPWP" },
                new DocumentItem { No = 7, Name = "SK Pemberi Kerja" }
            };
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

    private void ToggleExpand()
    {
        IsExpanded = !IsExpanded;
        StateHasChanged();
    }

    private void ToggleExpandPersonalInfo()
    {
        IsExpandedPersonalInfo = !IsExpandedPersonalInfo;
        StateHasChanged();
    }

    private void ToggleExpandDocument()
    {
        IsExpandedDocument = !IsExpandedDocument;
        StateHasChanged();
    }

    private void OnFilesChangedForDocument(InputFileChangeEventArgs e, DocumentItem document)
    {
        if (e != null && e.FileCount > 0 && document != null)
        {
            var files = e.GetMultipleFiles(e.FileCount);
            foreach (var file in files)
            {
                if (file != null && !string.IsNullOrEmpty(file.Name) && !document.Files.Contains(file.Name))
                {
                    document.Files.Add(file.Name);
                }
            }
            StateHasChanged();
        }
    }

    private void RemoveFile(DocumentItem document, string fileName)
    {
        if (document.Files.Contains(fileName))
        {
            document.Files.Remove(fileName);
            StateHasChanged();
        }
    }
    #endregion
}
