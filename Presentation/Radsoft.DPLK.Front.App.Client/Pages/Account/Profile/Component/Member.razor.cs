
using Microsoft.AspNetCore.Components.Forms;

namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Profile.Component;

#region Model
public class RiskProfileViewModel
{
    public int Count { get; set; }
    public long IdQuestion { get; set; }
    public string Question { get; set; }
    public List<RiskProfileAnswerViewModel> Answers { get; set; } = [];
    public RiskProfileAnswerViewModel AnswerSelected { get; set; }
}

public class RiskProfileAnswerViewModel
{
    public long IdAnswer { get; set; }
    public string Answer { get; set; }
    public string Description { get; set; }
    public int Score { get; set; }

    public string GetFullText()
    {
        if (string.IsNullOrEmpty(Description))
            return Answer;
        return $"{Answer} {Description}";
    }
}
#endregion

public partial class Member : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await GetPhDPSetting();
            _ = GetRiskProfileQuestions();
            _ = GetGroupParticipantInvestment();

            if (GroupParticipantMemberId != Guid.Empty)
            {
                await GetParticipantChangeRequest();
                await GetDetailMember();
                await GetDataFile();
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
    private IMapper _Mapper { get; set; }
    [Inject]
    private IGroupParticipantService _GroupParticipantService { get; set; }
    [Inject]
    private IRiskProfileService _RiskProfileService { get; set; }
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    [Inject]
    private IPhDpsettingService _PhDpsettingService { get; set; }
    [Inject]
    private IParticipantChangeRequestService _ParticipantChangeRequestService { get; set; }
    [CascadingParameter]
    private Index _Parent { get; set; }
    [Parameter]
    public EventCallback CallbackSubmit { get; set; }
    [Parameter]
    public EventCallback<Guid> NeedApproval { get; set; }
    [Parameter]
    public Guid GroupParticipantMemberId { get; set; } = Guid.Empty;
    [Parameter]
    public bool IsPic { get; set; } = false;
    #endregion

    #region Field Element
    private MudForm _Form;
    private MasterValue _AddressCityElement;
    private MasterValue _AddressDistrictElement;
    private MasterValue _AddressVillageElement;
    private Bank _BankElement;
    private BankBranch _BankBranchElement;
    private MasterValue _PositionElement;
    #endregion

    #region Field
    private bool _FormIsValid;

    private bool _InformationIsLoading;
    private GroupParticipantMemberResponse _Info = null;
    private GroupParticipantMemberRequest _InfoRequest = new();
    private GroupParticipantMemberRequest _InfoRequestTemp = new();
    private MasterValueReferenceModel _GenderSelectedItem = null;
    private MasterValueReferenceModel _AddressProvinceSelectedItem = null;
    private MasterValueReferenceModel _AddressCitySelectedItem = null;
    private MasterValueReferenceModel _AddressDistrictSelectedItem = null;
    private MasterValueReferenceModel _AddressVillageSelectedItem = null;
    private BankResponse _BankSelectedItem = null;
    private BankBranchResponse _BankBranchSelectedItem = null;

    private List<PhDpsettingResponse> _PhDpsettingItems = [];

    private int _PensionAge = 0;

    private MasterValueReferenceModel _GradeSelectedItem = null;

    private MasterValueReferenceModel _PositionSelectedItem = null;
    private List<string> _PositionIncludeCode = [];

    private bool _RiskProfileIsLoading;
    private List<RiskProfileViewModel> _RiskProfileQuestions = [];
    private GroupParticipantMemberRiskProfileResponse _RiskProfile = null;
    private string _RiskScoringProfileName = string.Empty;
    private int _RiskScoringValue = 0;
    private bool _RiskScoringIsLoading = false;

    private GroupParticipantMemberRiskProfileScoringRequest _RiskProfileRequestTemp = null;
    private List<GroupParticipantMemberRiskProfileAnswerRequest> _RiskProfileAnswerRequestTemp = null;

    private bool _FilesIsLoading;
    private List<FileViewModel> _Files =
    [
        new(1, GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_KTP.ToString(), "Salinan KTP", "Format dalam bentuk format .pdf atau .jpg", true, [".pdf", ".jpg", ".jpeg"], 2097152),
        new(2, GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_NPWP.ToString(), "Salinan NPWP", "Format dalam bentuk format .pdf atau .jpg", true, [".pdf", ".jpg", ".jpeg"], 2097152),
        new(3, GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_Kartu_Keluarga.ToString(), "Salinan Kartu Keluarga", "Format dalam bentuk scan .pdf", true, [".pdf"], 2097152),
        new(4, GroupParticipantMemberKelengkapanDokumen.GroupParticipantMember_Salinan_Buku_Tabungan.ToString(), "Salinan Buku Tabungan", "Format dalam bentuk scan .pdf", true, [".pdf"], 2097152)
    ];

    private List<Guid> _FileDeleted = [];

    private ParticipantChangeRequestResponse _ChangeRequest = null;
    private List<CompareDataWrapper> _DataChanged = [];
    #endregion

    #region Method
    private void ShowRiskProfileWarning()
    {
        var html = new MarkupString($@"
                <div class=""d-flex flex-md-row flex-column gap-4 p-5"">
                    <div class=""d-flex justify-center"">
                        <svg class=""mud-icon-root mud-svg-icon text-white"" viewBox=""0 0 24 24"" style=""font-size: 4rem;background: #3E97FF;border-radius: 50%;padding: 10px;"">
                            {Icons.Material.Outlined.Info}
                        </svg>
                    </div>
                    <div>
                        <p class=""fw-bold mb-1"">Penjelasan Singkat Produk dan Resiko Investasi DPLK (Perusahaan)</p>
                        
                        <p class=""fw-semibold mb-0"">1. Penjelasan Singkat</p>
                        <div class=""mb-3 ml-4"">
                            <ul style=""line-height: 2; list-style: disc;"">
                                <li>DPLK (Perusahaan) adalah Dana Pensiun Lembaga Keuangan (Perusahaan).</li>
                                <li>Dana DPLK (Perusahaan) adalah Dana Tabungan Pensiun yang dikelola oleh DPLK (Perusahaan) dan berpedoman pada undang-undang Dana Pensiun No 11 Tahun 1992 berikut ketentuan dan peraturan yang mengatur Program Pensiun berikut Perubahaannya.</li>
                                <li>DPLK (Perusahaan) melaksanakan Program Pensiun Iuran Pasti (PPIP) dan Program Pensiun Dana Kompensasi Pascakerja.</li>
                                <li>Peraturan Dana Pensiun adalah Peraturan Dana Pensiun Lembaga Keuangan (Perusahaan).</li>
                                <li>Data Peserta adalah Identitas Peserta sesuai KTP, Identitas Peserta Surat Menyurat, Ahli Peserta, Pihak yang ditunjuk, nomor telepon dan email kepada DPLK (Perusahaan).</li>
                            </ul>
                        </div>

                        <p class=""fw-semibold mb-0"">2. Investasi</p>
                        <div class=""mb-3 ml-4"">
                            <ul style=""line-height: 2; list-style: disc;""x>
                                <li>Deposito adalah terdiri dari jenis investasi Deposito Berjangka pada Bank Umum Konvensional, Deposito On Call pada Bank Umum Konvensional dan/atau Sertifikat Deposito pada Bank Umum Konvensional.</li>
                                <li>Deposito Syariah adalah terdiri dari jenis investasi Deposito Berjangka Syariah, Deposito On Call Syariah pada Bank Umum Syariah dan/atau Unit Usaha Syariah.</li>
                                <li>Pasar Uang adalah terdiri dari jenis investasi Tabungan pada Bank Umum Konvensional, Sertifikat Bank Indonesia, Surat Berharga Negara, Obligasi yang tercatat di Bursa Efek di Indonesia dan/atau Sukuk yang tercatat di Bursa Efek Indonesia yang memiliki jangka waktu dalam atau kurang dari 1 (satu) Tahun.</li>
                                <li>Pasar Uang Syariah adalah terdiri dari investasi Tabungan Syariah pada Bank Umum Syariah, Sertifikat Wadiah Bank Indonesia, Surat Berharga Negara Syariah dan/atau yang tercatat di Bursa Efek di Indonesia yang memiiki jangka waktu dalam atau kurang dari 1 (satu) tahun.</li>
                                <li>Obligasi adalah terdiri dari jenis investasi Surat Berharga Negara, Obligasi yang tercatat di Bursa Efek di Indonesia dan/atau Sukuk yang tercatat di Bursa Efek Indonesia.</li>
                                <li>Obligasi Syariah adalah terdiri dari jenis investasi Surat Berharga Syariah Negara dan/atau Sukuk yang tercatat di Bursa Efek di Indonesia.</li>
                                <li>Saham adalah jenis investasi saham yang tercatat di Bursa Efek di Indonesia.</li>
                                <li>Reksadana adalah terdiri dari jenis Investasi Reksadana saham dan/atau Reksadana Campuran.</li>
                                <li>Reksadana Syariah adalah terdiri dari jenis investasi Reksadana Syariah dan/atau Reksadana Campuran Syariah.</li>
                                <li>Peserta Hanya dapat memilih satu dari beberapa Paket Investasi yang disediakan.</li>
                                <li>Terhadap setiap risiko keuangan atas investasi maupun biaya yang meliputi biaya administrasi perubahan pilihan paket investasi setinggi-tingginya 5% yang timbul sebagai akibat memilih paket investasi dan/atau merubah paket investasi, maka Peserta dengan ini menyatakan bersedia untuk dan bertanggung jawab atas biaya dimaksud.</li>
                            </ul>
                        </div>
                        
                        <p class=""fw-semibold mb-0"">3. Faktor-faktor Risiko Portofolio Investasi DPLK (Perusahaan)</p>
                        <p class=""mb-1"">Risiko investasi pada portofolio investasi DPLK (Perusahaan) disebabkan oleh beberapa faktor antara lain:</p>
                        <div class=""mb-3"">
                            <p class=""mb-0"">a. Risiko Utama Portofolio Investasi</p>
                            <div class=""mb-1 ml-8"">
                                <ul style=""line-height: 2; list-style: disc;"">
                                    <li>Risiko Perubahan Perubahan Kondisi Ekonomi dan Politik seperti perubahan peraturan perundangan-undangan serta perubahan kebijakan ekonomi Nasional ataupun Internasional yang dapat mempengaruhi kinerja perusahaan-perusahaan (emiten) penerbit surat berharga yang tercatat di Bursa Efek di Indonesia atau Perbankan di Indonesia yang secara langsung dapat mempengaruhi portofolio DPLK (Perusahaan).</li>
                                    <li>Risiko Likuiditas dapat terjadi apabila peserta DPLK (Perusahaan) secara serentak melakukan pengalihan dana Pensiun ke DPLK lain atau DPPK sehingga Manager Investasi dapat dengan segera menyediakan dana untuk pengalihn dengan jumlah yang sangat besar.</li>
                                    <li>Risiko Wanprestasi (default) oleh Bank-Bank dan penerbit Surat Berharga (emiten) dapat terjadi akibat adanya kondisi luar biasa (force majeur, misal: bencana alam, kebakaran dan kerusuhan) yang menyebabkan kegagalan Bank / emiten untuk memenuhi kewajiban (terbayar pokok, bunga dan/atau berkurangnya nilai saham) sehingga mempengaruhi hasil investasi dan portofolio DPLK (Perusahaan).</li>
                                </ul>
                            </div>
                            
                            <p class=""mb-2"">b. Risiko-risiko Pada Instrumen Investasi</p>
                            <div class=""mb-1 ml-4"">    
                                <p class=""mb-1"">1) Instrumen Deposito</p>
                                <div class=""mb-1 ml-8"">
                                    <ul style=""line-height: 2; list-style: disc;"">
                                        <li>Risiko Gagal Bayar (Default Risk) : Risiko akibat penerbit (Bank) tidak dapat memenuhi kewajiban membayar bunga maupun pokok investasi.</li>
                                        <li>Risiko Perubahan Tingkat Suku Bunga (Interest Risk) : Risiko yang timbul akibat fluktuasi tingkat suku bunga yang berlaku di pasar.</li>
                                    </ul>
                                </div>
                                
                                <p class=""mb-1"">2) Instrumen Obligasi dan Pasar Uang</p>
                                <div class=""mb-1 ml-8"">
                                    <ul style=""line-height: 2; list-style: disc;"">
                                        <li>Risiko Gagal Bayar (Default Risk) : Risiko akibat penerbit (issuer) tidak dapat memenuhi kewajiban membayar bunga/kupon maupun pokok obligasi.</li>
                                        <li>Risiko Perubahan Tingkat Suku Bunga (Interest Risk) : risiko yang timbul akibat fluktuasi tingkat suku bunga yang berlaku dipasar.</li>
                                        <li>Risiko Likuiditas : kemudahan obligasi diperdagangkan di pasar sekunder.</li>
                                        <li>Risiko Reinvestasi: Risiko yang terjadi pada obligasi yang memiliki tingkat kupon rendah dengan jangka waktu yang panjang.</li>
                                        <li>Risiko Inflasi : Risiko yang disebabkan return/yield yang diperoleh dari investasi surat berharga lebih rendah dari tingkat inflasi.</li>
                                        <li>Risiko Penarikan/Pelunasan (Call Risk) : risiko yang dihadapi pemegang obligasi apabila penerbit (issuer) menggunakan hak opsinya dengan menarik kembali surat berharga sebelum jatuh tempo.</li>
                                        <li>Risiko Pasar (Market Risk) : Risiko yang terjadi karena adanya perubahan faktor-faktor ekonomi atau non-ekonomi yang mempengaruhi penurunan dari harga/nilai surat berharga yang dimiliki.</li>
                                        <li>Risiko Nilai Tukar : Risiko ini mungkin timbul karena kekayaan DPLK diinvestasikan pada Efek Pendapatan tetap, dan Instrumen Pasar Uang yang terkait baik secara langsung maupun tidak langsung terhadap pergerakan nilai tukar Rupiah dengan mata uang asing.</li>
                                    </ul>
                                </div>
                                
                                <p class=""mb-1"">3) Instrumen Saham</p>
                                <div class=""mb-1 ml-8"">
                                    <ul style=""line-height: 2; list-style: disc;"">
                                        <li>Systematic Risk disebut juga risiko pasar karena berkaitan dengan perubahan yang terjadi dipasar secara keseluruhan (diluar kegiatan perusahaan) seperti Risiko Inflasi, Risiko Nilai Tukar Mata Uang (Kurs) dan Risiko Tingkat Suku Bunga.</li>
                                        <li>Unsystematic Risk merupakan risiko spesifikasi Perusahaan karena tergantung dari kondisi mikro perusahaan seperti Risiko Industri, Operating Laverage Risk dan lain-lain. Risiko ini dapat diminimalkan dengan melakukan diversifikasi pada banyak sekuritas dengan pembentukan portofolio.</li>
                                    </ul>
                                </div>
                                
                                <p class=""mb-1"">4) Instrumen Reksa Dana</p>
                                <div class=""mb-1 ml-8"">
                                    <ul style=""line-height: 2; list-style: disc;"">
                                        <li>Risiko menurunnya NAB (Nilai Aktiva Bersih) Unit Penyertaan : merupakan penurunan harga pasar dari instrumen investasi yang dimasukan dalam portofolio Reksa Dana dibandingkan dari harga pembelian awal.</li>
                                        <li>Risiko likuiditas : kemudahan sebuah efek utan dan instrumen pasar uang dapat dijual atau mendekati nilai wajarnya tergantung pada volume yang diperdagangan di bursa.</li>
                                        <li>Risiko Pasar : Risiko yang terjadi karena adanya perubahan faktor-faktor ekonomi atau non-ekonomi yang mempengaruhi penurunan dari harga/nilai instrumen efek utang dan instrumen pasar uang yang dimiliki.</li>
                                        <li>Risiko Default : Risiko yang terjadi apabila Manajer Investasi membeli efek utang atau instrumen pasar uang yang issuernya mengalami kesulitan membayar kewajiban dan,</li>
                                        <li>Risiko-risiko yang dapat terjadi pada portofolio Reksa Dana diakibatkan risiko point a,b dan c diatas.</li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        
                        <div>
                            <p class=""fw-semibold mb-0"">4. Perpajakan</p>
                            <p>Bagi Peserta yang menerima manfaat pensiun akan dikenakan pajak sesuai ketentuan yang belaku, Manfaat pensiun yang dikenakan Pajak adalah Penarikan Akumulasi Iuran, Pensiun Cacat, Pensiun Dipercepat, Pensiun Cacat, Pensiun Dipercepat, Pensiun Meninggal Dunia dan/atau Pensiun Normal.</p>
                        </div>
                    </div>
                </div>
            ");

        _DialogService.ShowMessageBox("", html, yesText: null, options: DialogWidth.MD);
    }

    private void SetFormMode(bool value)
    {
        if (!value)
        {
            SetDataRequest();
            SetDataRiskProfileRequest();
        }

        _Parent.SetFormMode(value);
    }

    private async Task GetGroupParticipantInvestment()
    {
        _InformationIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = null,
                Length = null,
                Filter =
                [
                    new("groupparticipantid", $"{_Parent._MainContent._LoggedUser.GroupParticipantId}")
                ],
                Sort = new("createdat", SortTypeEnum.DESC)
            };
            var res = await _GroupParticipantService.InvestmentList(req);
            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();
                if (obj is not null)
                {
                    _PensionAge = obj.PensionAge ?? 0;
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetGroupParticipantInvestment :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetGroupParticipantInvestment :: {ex.Message}");
        }

        _InformationIsLoading = false;
        StateHasChanged();
    }
    
    private async Task GetDetailMember()
    {
        _InformationIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupParticipantService.MemberDetail(GroupParticipantMemberId);
            if (res.Succeeded)
            {
                _Info = res.Data;
                SetDataRequest();
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _InformationIsLoading = false;
        StateHasChanged();
    }

    private void SetDataRequest()
    {
        _InfoRequest = _Mapper.Map<GroupParticipantMemberRequest>(_Info);
        _InfoRequestTemp = _Mapper.Map<GroupParticipantMemberRequest>(_Info);

        _GenderSelectedItem = _Info.Gender;
        _AddressProvinceSelectedItem = _Info.Province;
        _AddressCitySelectedItem = _Info.Municipal;
        _AddressDistrictSelectedItem = _Info.District;
        _AddressVillageSelectedItem = _Info.UrbanVillage;
        _GradeSelectedItem = _Info.Grade;
        _PositionSelectedItem = _Info.Position;

        if (_Info.CoreBankId.HasValue)
        {
            _BankSelectedItem = new(_Info.CoreBankId.Value, _Info.BankName);

            if (_Info.CoreBankBranchId.HasValue)
                _BankBranchSelectedItem = new(_Info.CoreBankBranchId.Value, _Info.CoreBankId.Value, _Info.BankBranchName);
        }

        if (_Info.Grade is not null)
            _PositionIncludeCode = [.. _PhDpsettingItems.Where(a => a.Grade.Code == _Info.Grade.Code).Select(a => a.Position.Code)];

        _FileDeleted.Clear();

        foreach (var file in _Files)
        {
            var fileNew = file.Items.Where(a => a.Id == Guid.Empty).ToList();
            foreach (var del in fileNew)
            {
                file.Items.Remove(del);
            }
        }
    }

    private async Task GetRiskProfileMember()
    {
        try
        {
            var res = await _GroupParticipantService.MemberRiskProfileList(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new("groupparticipantmemberid", GroupParticipantMemberId.ToString()),
                    new("additional_filter", "with_answer")
                ],
                Sort = new("createdat", SortTypeEnum.ASC)
            });
            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();
                if (obj is not null)
                {
                    _RiskProfile = obj;

                    SetDataRiskProfileRequest();
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetRiskProfile :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetRiskProfile :: {ex.Message}");
        }
    }

    private void SetDataRiskProfileRequest()
    {
        _RiskScoringProfileName = _RiskProfile?.ProfileName ?? string.Empty;
        _RiskScoringValue = _RiskProfile?.TotalScore ?? 0;

        if (_RiskProfile is not null)
        {
            foreach (var item in _RiskProfile.Answers)
            {
                var _obj = _RiskProfileQuestions.Where(a => a.IdQuestion == item.CoreRiskProfileQuestionId).FirstOrDefault();
                _obj.AnswerSelected = _obj.Answers.Where(a => a.IdAnswer == item.CoreRiskProfileAnswerId).FirstOrDefault();
            }
        }

        if (!IsPic)
        {
            _RiskProfileRequestTemp = new GroupParticipantMemberRiskProfileScoringRequest
            {
                ProfileName = _RiskProfile?.ProfileName ?? string.Empty,
                TotalScore = _RiskProfile?.TotalScore ?? 0,
                Date = DateTime.Today,
                Answers = null,
                CoreGroupParticipantMemberId = null,
                CoreGroupParticipantMemberRiskProfileId = null,
                GroupParticipantMemberId = Guid.Empty
            };

            _RiskProfileAnswerRequestTemp = [.. _RiskProfile.Answers.Select(a => new GroupParticipantMemberRiskProfileAnswerRequest
                {
                    CoreRiskProfileQuestionId = a.CoreRiskProfileQuestionId,
                    RiskProfileQuestionText = a.RiskProfileQuestionText,
                    CoreRiskProfileAnswerId = a.CoreRiskProfileAnswerId,
                    RiskProfileAnwserText = a.RiskProfileAnwserText,
                    Score = a.Score,
                    CoreGroupParticipantMemberRiskProfileAnswerId = null,
                    CoreGroupParticipantMemberRiskProfileId = null,
                    GroupParticipantMemberRiskProfileId = Guid.Empty
                })];
        }
    }

    private async Task GetRiskProfileQuestions()
    {
        _RiskProfileIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _RiskProfileService.ListQuestion(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("additional_filter", "with_answer")
                ],
                Sort = new SortRequest("riskprofilequestionid", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                int count = 65;
                _RiskProfileQuestions = [.. res.List.Select(a => new RiskProfileViewModel
                {
                    Count = count++,
                    IdQuestion = a.Id,
                    Question = a.Question,
                    Answers = [.. a.Answers.Select(b => new RiskProfileAnswerViewModel
                    {
                        IdAnswer = b.Id,
                        Answer = b.Answer,
                        Description = b.Description,
                        Score = b.Score
                    })]
                })];

                if (GroupParticipantMemberId != Guid.Empty)
                    await GetRiskProfileMember();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetRiskProfileQuestions :: {ex.Message}");
        }

        _RiskProfileIsLoading = false;
        StateHasChanged();
    }

    private async Task GetRiskProfileScoring()
    {
        _RiskScoringIsLoading = true;
        StateHasChanged();

        try
        {

            var score = _RiskProfileQuestions.Any(a => a.AnswerSelected == null) ? 0 : _RiskProfileQuestions.Sum(a => a.AnswerSelected.Score);

            var res = await _RiskProfileService.ListScoring(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("scorebetween", $"{score}")
                ],
                Sort = new SortRequest("riskprofilescoringid", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();

                _RiskScoringProfileName = obj?.ProfileName ?? string.Empty;
                _RiskScoringValue = score;


            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetRiskProfileScoring :: {ex.Message}");
        }

        _RiskScoringIsLoading = false;
        StateHasChanged();
    }

    private void QuestionAnswered(long idAnswer, RiskProfileViewModel model)
    {
        model.AnswerSelected = model.Answers
            .Where(a => a.IdAnswer == idAnswer)
            .FirstOrDefault();
        StateHasChanged();

        _ = GetRiskProfileScoring();
    }

    private void DoGetRiskProfileScoring()
    {
        if (_RiskProfileQuestions.Any(a => a.AnswerSelected == null))
        {
            _Snackbar.ShowWarning("Harap Isi Pertanyaan Yang Belum Diisi!");
            return;
        }

        _ = GetRiskProfileScoring();
    }

    private async Task GetDataFile()
    {
        _FilesIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _RepositoryService.List(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new("code", $"{GroupParticipantMemberId}"),
                    new("moduls", JsonSerializer.Serialize(Enum.GetNames<GroupParticipantMemberKelengkapanDokumen>()))
                ],
                Sort = new("modul", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                if (res.List.Count > 0)
                {
                    foreach (var item in _Files)
                    {
                        item.Items = [.. res.List
                            .Where(a => a.Modul == item.Kode)
                            .Select(a => new FileViewModel
                            {
                                Id = a.Id,
                                Kode = a.Modul,
                                Filename = a.FileName,
                                IsUploaded = true,
                                IsLoading = false
                            })];
                    }

                    SetTempFile();
                }
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataFile :: {ex.Message}");
        }

        _FilesIsLoading = false;
        StateHasChanged();
    }

    private async Task UploadFileChanged(InputFileChangeEventArgs e, FileViewModel m)
    {
        try
        {
            var fileOverSizeLimit = e.GetMultipleFiles(e.FileCount)
                .Where(d => d.Size > m.Size)
                .ToList();
            if (fileOverSizeLimit.Count > 0)
            {
                string html = "<p>Berikut Adalah File Yang Ukurannya Tidak Boleh Lebih Besar Dari 2MB.</p> <ul style='list-style: initial !important;'>";
                html += string.Join("", fileOverSizeLimit.Select(_ => $"<li>{_.Name}</li>").ToList());
                html += "</ul>";
                _ = _DialogService.ShowError(message: html);
                return;
            }

            var files = e.GetMultipleFiles(e.FileCount);
            var exts = files.Select(a => StaticMethod.GetExtension(a.Name.ToLower())).ToList();

            if (exts.Any(a => !m.AcceptTypes.Contains(a)))
            {
                _ = _DialogService.ShowError(message: $"<p>Format file yang harus diupload adalah {m.GetAcceptType()}</p>");
                return;
            }

            foreach (var file in files)
            {
                var buffers = new byte[file.Size];
                await using (var stream = file.OpenReadStream(file.Size))
                await using (var ms = new MemoryStream())
                {
                    await stream.CopyToAsync(ms);
                    buffers = ms.ToArray();
                }

                m.Items.Add(new FileViewModel
                {
                    Id = Guid.Empty,
                    Kode = m.Kode,
                    Filename = file.Name,
                    MimeType = file.ContentType,
                    FileBytes = buffers
                });
            }

            StateHasChanged();
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at UploadFilePerubahan :: {ex.Message}");
        }
    }

    private async Task PreviewFile(FileViewModel m)
    {
        m.IsLoading = true;
        StateHasChanged();

        try
        {
            if (m.IsUploaded)
            {
                var res = await _RepositoryService.GetByte(m.Id);
                if (res.Succeeded)
                    ShowDialogPreviewFile(res.Data.MimeType, res.Data.File, res.Data.Filename);
                else
                    _Snackbar.ShowError($"Something went wrong while request at Preview File :: {res.GetErrorMessage()}");
            }
            else
                ShowDialogPreviewFile(m.MimeType, m.FileBytes, m.Filename);
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Preview File :: {ex.Message}");
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    private void ShowDialogPreviewFile(string mimeType, byte[] bytes, string filename)
    {
        _ = _DialogService.ShowAsync<DialogPreviewFile>($"Preview '{filename}'", new DialogParameters
        {
            ["MimeType"] = mimeType,
            ["FileBytes"] = bytes
        }, DialogWidth.FullScreen);
    }

    private void DeleteFile(string kode, FileViewModel m)
    {
        if (m.Id == Guid.Empty)
        {
            var file = _Files
                .Where(a => a.Kode == kode)
                .Select(a => a.Items)
                .FirstOrDefault();
            file.Remove(m);
        }
        else
            _FileDeleted.Add(m.Id);
    }

    private string TextClasses(FileViewModel m)
    {
        string result = string.Empty;
        if (_FileDeleted.Contains(m.Id))
            result = "text-danger fw-bold";
        else if (m.Id == Guid.Empty)
            result = "text-success fw-bold";
        return result;
    }

    private Color IconColor(FileViewModel m)
    {
        Color result = Color.Default;
        if (_FileDeleted.Contains(m.Id))
            result = Color.Error;
        else if (m.Id == Guid.Empty)
            result = Color.Success;
        return result;
    }

    private IMask MaskNomor()
    {
        return new PatternMask("0000 0000 0000 0000 0000")
        {
            CleanDelimiters = true
        };
    }

    private IMask MaskPhoneNumber()
    {
        return new PatternMask("0000 0000 0000")
        {
            CleanDelimiters = true
        };
    }

    private async Task RegionClear(int i)
    {
        if (i <= 1)
            await _AddressCityElement.Clear();

        if (i <= 2)
            await _AddressDistrictElement.Clear();

        if (i <= 3)
            await _AddressVillageElement.Clear();
    }

    private string ValidatePhoneNumber(string value)
    {
        string result = null;
        try
        {
            if (!string.IsNullOrEmpty(value))
            {
                if (!value.StartsWith("0"))
                {
                    result = "Nomor tidak valid!";
                    return result;
                }

                if (value.Length > 13)
                {
                    result = "Panjang digit nomor tidak valid!";
                    return result;
                }
            }
        }
        catch
        {
            result = "Nomor tidak valid!";
        }
        return result;
    }

    private async Task GetPhDPSetting()
    {
        _Parent._MainContent.ShowLoading(true);

        try
        {
            var req = new ListRequest
            {
                Start = null,
                Length = null,
                Filter =
                [
                    new("coreorganizationid", $"{_Parent._MainContent._LoggedUser.CoreOrganizationId}")
                ],
                Sort = new("createdat", SortTypeEnum.DESC)
            };
            var res = await _PhDpsettingService.List(req);
            if (res.Succeeded)
            {
                if (res.List.Count > 0)
                {
                    _PhDpsettingItems = res.List;
                    StateHasChanged();
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetPhDPSetting :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetPhDPSetting :: {ex.Message}");
        }

        _Parent._MainContent.ShowLoading(false);
    }

    private async Task GetParticipantChangeRequest()
    {
        _InformationIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _ParticipantChangeRequestService.List(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new("status", StatusApproval.ProcessApprovalEdit.ToString()),
                    new("participanttype", ParticipantType.Group.ToString()),
                    new("participantid", GroupParticipantMemberId.ToString())
                ],
                Sort = new("createdat", SortTypeEnum.DESC)
            });

            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();
                if (obj is not null)
                {
                    _ChangeRequest = obj;

                    await GetDataChange();

                    if (IsPic)
                    {
                        await NeedApproval.InvokeAsync(obj.Id);
                    }
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Participant Change Request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Participant Change Request :: {ex.Message}");
        }

        _InformationIsLoading = false;
        StateHasChanged();
    }

    private async Task GetDataChange()
    {
        try
        {
            var res = await _ParticipantChangeRequestService.GetDataChange(_ChangeRequest.Id);
            if (res.Succeeded)
            {
                _DataChanged = JsonSerializer.Deserialize<List<CompareDataWrapper>>(res.Data);
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetDataChange :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataChange :: {ex.Message}");
        }
    }

    private void SetTempFile()
    {
        if (_DataChanged.Count == 0)
            return;

        var file = _DataChanged.Where(a => a.Section == "File").FirstOrDefault();
        if (file is not null)
        {
            foreach (var item in file.Items)
            {
                var obj = _Files.Where(a => a.Kode == item.Field).FirstOrDefault();
                if (item.Type == "Add")
                {
                    var fileObj = JsonSerializer.Deserialize<FileByteModel>(item.AfterValue);
                    obj.Items.Add(new FileViewModel
                    {
                        Kode = item.Field,
                        Filename = fileObj?.Filename,
                        MimeType = fileObj?.MimeType,
                        FileBytes = fileObj?.File
                    });
                }
                else if (item.Type == "Delete")
                {
                    _FileDeleted.Add(Guid.Parse(item.AfterValue));
                }
            }
        }
    }

    private void GradeOnChange(MasterValueReferenceModel data)
    {
        _GradeSelectedItem = data;
        _PositionIncludeCode = [];
        
        if (data is not null)
            _PositionIncludeCode = [.. _PhDpsettingItems.Where(a => a.Grade.Code == data.Code).Select(a => a.Position.Code)];

        StateHasChanged();

        _PositionElement?.ClearItem();
        _ = _PositionElement?.Clear();
        _ = _PositionElement?.SetItem(null);
    }

    private async Task<bool> Validate()
    {
        bool result = true;

        await _Form.Validate();
        List<string> validate = [];

        if (!_FormIsValid)
            validate.Add("Ada beberapa field yang belum terisi!");

        if (_RiskProfileQuestions.Any(a => a.AnswerSelected is null))
            validate.Add("Ada beberapa pilihan pada Penilaian Risiko Investasi Peserta yang tidak dipilih");

        foreach (var file in _Files)
        {
            if (file.Items.Count == 0)
                validate.Add($"Belum ada lampiran file untuk <span class='fw-semibold'>{file.Title}</span>");
            else if (!file.Items.Any(a => a.Id == Guid.Empty) && file.Items.Any(a => a.Id != Guid.Empty && _FileDeleted.Contains(a.Id)))
                validate.Add($"Ada lampiran file yang akan dihapus di \"{file.Title}\", Harap lampirkan file yang baru");
        }

        if (validate.Count > 0)
        {
            _ = _DialogService.ShowError(message: $"<ul style='list-style: initial !important;'>{(string.Join("", validate.Select(a => $"<li>{a}</li>")))}</ul>");
            result = false;
        }
        return result;
    }

    private async Task Submit()
    {
        if (!await Validate())
            return;

        if (!await _DialogService.Confirm())
            return;

        _Parent._MainContent.ShowLoading(true);
        StateHasChanged();

        try
        {
            _InfoRequest.GroupParticipantId = _Parent._MainContent._LoggedUser.GroupParticipantId;
            _InfoRequest.CoreGroupParticipantId = _Parent._MainContent._LoggedUser.CoreGroupParticipantId;
            _InfoRequest.PensionAge = _PensionAge;
            _InfoRequest.GenderCode = _GenderSelectedItem.Code;
            _InfoRequest.GradeCode = _GradeSelectedItem.Code;
            _InfoRequest.PositionCode = _PositionSelectedItem.Code;
            _InfoRequest.ProvinceCode = _AddressProvinceSelectedItem.Code;
            _InfoRequest.MunicipalCode = _AddressCitySelectedItem.Code;
            _InfoRequest.DistrictCode = _AddressDistrictSelectedItem.Code;
            _InfoRequest.UrbanVillageCode = _AddressVillageSelectedItem.Code;
            _InfoRequest.CoreBankId = _BankSelectedItem.CoreBankId;
            _InfoRequest.CoreBankBranchId = _BankBranchSelectedItem.CoreBankBranchId;

            _InfoRequest.RiskProfile = new GroupParticipantMemberRiskProfileScoringRequest
            {
                ProfileName = _RiskScoringProfileName,
                TotalScore = _RiskProfileQuestions.Sum(a => a.AnswerSelected.Score),
                Date = DateTime.Now,
                Answers = [.. _RiskProfileQuestions.Select(a => new GroupParticipantMemberRiskProfileAnswerRequest
                {
                    CoreRiskProfileQuestionId = a.IdQuestion,
                    RiskProfileQuestionText = a.Question,
                    CoreRiskProfileAnswerId = a.AnswerSelected.IdAnswer,
                    RiskProfileAnwserText = !string.IsNullOrEmpty(a.AnswerSelected.Description) ? $"{a.AnswerSelected.Answer} {a.AnswerSelected.Description}" : a.AnswerSelected.Answer,
                    Score = a.AnswerSelected.Score
                })]
            };

            _InfoRequest.Attachments = [.. _Files
                .SelectMany(a => a.Items)
                .Where(a => a.Id == Guid.Empty)
                .Select(a => new RepositoryRequest
                {
                    Code = "0",
                    Modul = a.Kode,
                    FileByte = new FileByteModel
                    {
                        File = a.FileBytes,
                        Filename = a.Filename,
                        MimeType = a.MimeType
                    },
                    Description = a.Description,
                    Replace = false
                })];
            _InfoRequest.AttachmentDeletedIds = _FileDeleted;

            //Console.WriteLine(JsonSerializer.Serialize(_InfoRequest));

            StatusResponse res = null;
            if (GroupParticipantMemberId == Guid.Empty)
                res = await _GroupParticipantService.MemberAdd(_InfoRequest);
            else
                res = await _GroupParticipantService.MemberEdit(GroupParticipantMemberId, _InfoRequest);

            if (res is not null && res.Succeeded)
            {
                _Snackbar.ShowSuccess("Proses Berhasil");
                await CallbackSubmit.InvokeAsync();
            }
            else if (res is not null && !res.Succeeded && res.Code != 500)
                _ = _DialogService.ShowError(message: res.GetErrorMessage());
            else if (res is not null && !res.Succeeded && res.Code == 500)
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
            else if (res is null)
                _Snackbar.ShowError("Something Went Wrong! Response is null!");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        _Parent._MainContent.ShowLoading(false);
        StateHasChanged();
    }

    private async Task RequestChangeData()
    {
        var fieldEdited = await GetFieldEdited();
        
        if (!fieldEdited.Status)
            return;

        foreach (var _ in fieldEdited.Data.ToList())
        {
            if (_.Items.Count == 0)
                fieldEdited.Data.Remove(_);
        }

        if (fieldEdited.Data.Count == 0)
        {
            _Snackbar.ShowInfo("Tidak Ada Perubahan Data");
            return;
        }

        //Console.WriteLine(JsonSerializer.Serialize(fieldEdited.Data));

        if (!await _DialogService.Confirm())
            return;

        _Parent._MainContent.ShowLoading(true);
        StateHasChanged();

        try
        {
            var res = await _ParticipantChangeRequestService.Submit(new SubmitParticipantChangeRequestRequest
            {
                CoreParticipantId = _Parent._MainContent._LoggedUser.CoreGroupParticipantMemberId,
                ParticipantId = _Parent._MainContent._LoggedUser.GroupParticipantMemberId,
                ParticipantType = ParticipantType.Group,
                DataChange = JsonSerializer.Serialize(fieldEdited.Data)
            });

            if (res.Succeeded)
            {
                SetFormMode(false);
                _Snackbar.ShowSuccess("Process Successful");
                await GetParticipantChangeRequest();
                SetTempFile();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        _Parent._MainContent.ShowLoading(false);
        StateHasChanged();
    }

    private async Task<(bool Status, List<CompareDataWrapper> Data)> GetFieldEdited()
    {
        List<CompareDataWrapper> result = [];

        try
        {
            if (!await Validate())
                return (false, result);

            #region Info
            _InfoRequest.ProvinceCode = _AddressProvinceSelectedItem?.Code ?? _InfoRequest.ProvinceCode;
            _InfoRequest.MunicipalCode = _AddressCitySelectedItem?.Code ?? _InfoRequest.MunicipalCode;
            _InfoRequest.DistrictCode = _AddressDistrictSelectedItem?.Code ?? _InfoRequest.DistrictCode;
            _InfoRequest.UrbanVillageCode = _AddressVillageSelectedItem?.Code ?? _InfoRequest.UrbanVillageCode;

            var info = new CompareDataWrapper(_Info.Id.ToString(), "Info", CompareMethod.DoCompareData(_InfoRequestTemp, _InfoRequest));
            var addressProvinceCode = info.Items.Where(_ => _.Field == "ProvinceCode").FirstOrDefault();
            if (addressProvinceCode != null)
            {
                addressProvinceCode.BeforeValueText = _Info?.Province?.Value ?? string.Empty;
                addressProvinceCode.AfterValueText = _AddressProvinceSelectedItem?.Value ?? string.Empty;
            }

            var addressMunicipalCode = info.Items.Where(_ => _.Field == "MunicipalCode").FirstOrDefault();
            if (addressMunicipalCode != null)
            {
                addressMunicipalCode.BeforeValueText = _Info?.Municipal?.Value ?? string.Empty;
                addressMunicipalCode.AfterValueText = _AddressCitySelectedItem?.Value ?? string.Empty;
            }

            var addressDistrictCode = info.Items.Where(_ => _.Field == "DistrictCode").FirstOrDefault();
            if (addressDistrictCode != null)
            {
                addressDistrictCode.BeforeValueText = _Info?.District?.Value ?? string.Empty;
                addressDistrictCode.AfterValueText = _AddressDistrictSelectedItem?.Value ?? string.Empty;
            }

            var addressUrbanVillageCode = info.Items.Where(_ => _.Field == "UrbanVillageCode").FirstOrDefault();
            if (addressUrbanVillageCode != null)
            {
                addressUrbanVillageCode.BeforeValueText = _Info?.UrbanVillage?.Value ?? string.Empty;
                addressUrbanVillageCode.AfterValueText = _AddressVillageSelectedItem?.Value ?? string.Empty;
            }

            result.Add(info);
            #endregion

            #region Risk Profile
            var riskProfileRequest = new GroupParticipantMemberRiskProfileScoringRequest
            {
                ProfileName = _RiskScoringProfileName,
                TotalScore = _RiskProfileQuestions.Sum(a => a.AnswerSelected.Score),
                Date = DateTime.Today,
                Answers = null,
                CoreGroupParticipantMemberId = null,
                CoreGroupParticipantMemberRiskProfileId = null,
                GroupParticipantMemberId = Guid.Empty
            };

            var riskProfile = new CompareDataWrapper(_Info.Id.ToString(), "RiskProfile", CompareMethod.DoCompareData(_RiskProfileRequestTemp, riskProfileRequest));
            result.Add(riskProfile);

            var riskProfileAnswerRequest = _RiskProfileQuestions.Select(a => new GroupParticipantMemberRiskProfileAnswerRequest
            {
                CoreRiskProfileQuestionId = a.IdQuestion,
                RiskProfileQuestionText = a.Question,
                CoreRiskProfileAnswerId = a.AnswerSelected.IdAnswer,
                RiskProfileAnwserText = !string.IsNullOrEmpty(a.AnswerSelected.Description) ? $"{a.AnswerSelected.Answer} {a.AnswerSelected.Description}" : a.AnswerSelected.Answer,
                Score = a.AnswerSelected.Score,
                CoreGroupParticipantMemberRiskProfileAnswerId = null,
                CoreGroupParticipantMemberRiskProfileId = null,
                GroupParticipantMemberRiskProfileId = Guid.Empty
            }).ToList();

            foreach (var oldData in _RiskProfileAnswerRequestTemp)
            {
                var newdata = riskProfileAnswerRequest.Where(a => a.CoreRiskProfileQuestionId == oldData.CoreRiskProfileQuestionId).FirstOrDefault();
                var riskProfileAnswer = new CompareDataWrapper(oldData.CoreRiskProfileQuestionId.ToString(), "RiskProfileAnswer", CompareMethod.DoCompareData(oldData, newdata));
                riskProfileAnswer.Text = oldData.RiskProfileQuestionText;
                result.Add(riskProfileAnswer);
            }
            #endregion

            #region File
            var obj = new CompareDataWrapper
            {
                Id = "0",
                Section = "File",
                Items = []
            };

            foreach (var item in _Files)
            {
                foreach (var _item in item.Items)
                {
                    var objItem = new CompareData
                    {
                        Field = _item.Kode
                    };

                    if (_item.Id == Guid.Empty)
                    {
                        objItem.Type = "Add";
                        objItem.AfterValue = JsonSerializer.Serialize(new FileByteModel(_item.Filename, _item.MimeType, _item.FileBytes));
                        objItem.AfterValueText = _item.Filename;
                        obj.Items.Add(objItem);
                    }
                    else if (_item.Id != Guid.Empty && _FileDeleted.Contains(_item.Id))
                    {
                        objItem.Type = "Delete";
                        objItem.BeforeValueText = _item.Filename;
                        objItem.AfterValue = _item.Id.ToString();
                        objItem.AfterValueText = "File Akan Dihapus";
                        obj.Items.Add(objItem);
                    }
                }
            }

            result.Add(obj);
            #endregion
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            _Snackbar.ShowError($"Something went wrong at GetFieldEdited :: {ex.Message}");
        }
        return (true, result);
    }

    private string SignChanged(string section, string field)
    {
        string result = string.Empty;
        if (_DataChanged.Count > 0)
        {
            if (CompareMethod.CheckIsFieldChanged(_DataChanged, section, field))
                result = "text-warning";
        }
        return result;
    }

    private string GetValueChanged(string section, string field, string defaultValue)
    {
        string result = defaultValue;
        if (_DataChanged.Count > 0)
            result = CompareMethod.GetValueChanged(_DataChanged, section, field, defaultValue);
        return result;
    }

    private string SignChangeRiskProfileAnswer(string id)
    {
        string result = string.Empty;
        var obj = _DataChanged.Where(a => a.Id == id && a.Section == "RiskProfileAnswer").ToList();
        if (obj.Count > 0)
        {
            if (CompareMethod.CheckIsFieldChanged(obj, "RiskProfileAnswer", "RiskProfileAnwserText"))
                result = "text-warning";
        }
        return result;
    }

    private string GetValueChangedRiskProfileAnswer(string id, string defaultValue)
    {
        string result = defaultValue;
        var obj = _DataChanged.Where(a => a.Id == id && a.Section == "RiskProfileAnswer").ToList();
        if (obj.Count > 0)
            result = CompareMethod.GetValueChanged(obj, "RiskProfileAnswer", "RiskProfileAnwserText", defaultValue);
        return result;
    }
    #endregion
}
