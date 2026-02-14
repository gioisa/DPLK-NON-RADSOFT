using Microsoft.Extensions.Options;
using Radsoft.DPLK.Front.Core.Attributes;

namespace Radsoft.DPLK.Front.Core.Command;

public class ParticipantSubmitApiResponse
{
    public string ParticipantDocumentNo { get; set; }
    public long ParticipantId { get; set; }
    public long ParticipantAddressIdentitasId { get; set; }
    public long ParticipantAddressKantorId { get; set; }
    public long ParticipantAddressKorespondensiId { get; set; }
    public long ParticipantRiskProfileId { get; set; }
    public Dictionary<long, long> ParticipantRiskProfileAnswerIds { get; set; } = [];
    public long ParticipantInvestmentId { get; set; }
    public Dictionary<string, long> ParticipantBankAccountIds { get; set; } = [];
}

internal class SubmitParticipantHandler : IRequestHandler<SubmitParticipantRequest, StatusResponse>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IHttpRequestHelper _HttpRequestHelper;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;
    private readonly ApplicationConfig _ApplicationConfig;

    public SubmitParticipantHandler(
        ILogger<SubmitParticipantHandler> logger,
        IMediator mediator,
        IHttpRequestHelper httpRequestHelper,
        IUnitOfWork<ApplicationDBContext> context,
        IOptions<ApplicationConfig> applicationConfigOptions)
    {
        _Logger = logger;
        _Mediator = mediator;
        _HttpRequestHelper = httpRequestHelper;
        _Context = context;
        _ApplicationConfig = applicationConfigOptions.Value;
    }

    public async Task<StatusResponse> Handle(SubmitParticipantRequest request, CancellationToken cancellationToken)
    {
        StatusResponse result = new();
        try
        {
            var mapUserAccountParticipant = await _Context.Entity<Data.Model.MapUserAccountParticipant>()
                .Where(a => a.UserAccountId == request.UserAccountId)
                .FirstOrDefaultAsync();

            #region Validasi
            result = await Validate(mapUserAccountParticipant.DataParticipantId.Value);
            if (!result.Succeeded)
                return result;
            #endregion

            var participant = await _Context.Entity<Data.Model.Participant>()
                .Where(a => a.ParticipantId == mapUserAccountParticipant.DataParticipantId)
                .FirstOrDefaultAsync();

            var addresses = await _Context.Entity<Data.Model.ParticipantAddress>()
                .Where(a => a.ParticipantId == mapUserAccountParticipant.DataParticipantId)
                .ToListAsync();

            var riskProfile = await _Context.Entity<Data.Model.ParticipantRiskProfile>()
                .Include(a => a.ParticipantRiskProfileAnswer)
                .Where(a => a.ParticipantId == mapUserAccountParticipant.DataParticipantId)
                .FirstOrDefaultAsync();

            var investment = await _Context.Entity<Data.Model.ParticipantInvestment>()
                .Where(a => a.ParticipantId == mapUserAccountParticipant.DataParticipantId)
                .FirstOrDefaultAsync();

            var bankAccounts = await _Context.Entity<Data.Model.ParticipantBankAccount>()
                .Where(a => a.ParticipantId == mapUserAccountParticipant.DataParticipantId)
                .ToListAsync();

            var repositoryFiles = await _Context.Entity<Data.Model.Repository>()
                .Where(a => a.Code == mapUserAccountParticipant.DataParticipantId.ToString())
                .AsNoTracking()
                .Select(a => new
                {
                    a.RepositoryId,
                    a.Code,
                    a.ModulId,
                    a.Modul,
                    Replace = true,
                    a.Description,
                    File = new
                    {
                        a.FileName,
                        a.MimeType,
                        a.Base64
                    }
                })
                .ToListAsync();

            var req = new
            {
                Info = new
                {
                    participant.Name,
                    participant.CompanyName,
                    participant.DateOfBirth,
                    participant.EffectiveWorkingDate,
                    participant.Email,
                    participant.IdCardNumber,
                    participant.MobilePhone,
                    participant.MothersMaidenName,
                    GenderCode = participant.MvGender,
                    IdCardTypeCode = participant.MvIdCardType,
                    MaritalStatusCode = participant.MvMaritalStatus,
                    OccupationCode = participant.MvOccupation,
                    OccupationOther = participant.MvOccupationOther,
                    OccupationStatusCode = participant.MvOccupationStatus,
                    OccupationStatusOther = participant.MvOccupationStatusOther,
                    PlaceOfBirthProvinceCode = participant.MvPlaceOfBirthProvince,
                    ReligionCode = participant.MvReligion,
                    participant.NameAlias,
                    participant.PlaceOfBirth,
                    participant.Tin,
                    ProductId = participant.CoreProductId
                },
                Addresses = addresses.Select(a => new
                {
                    ParticipantId = 0,
                    a.AddressLine1,
                    a.AddressLine2,
                    a.AddressLine3,
                    a.Rt,
                    a.Rw,
                    AddressTypeCode = a.MvAddressType,
                    DistrictCode = a.MvDistrict,
                    MunicipalCode = a.MvMunicipal,
                    ProvinceCode = a.MvProvince,
                    UrbanVillageCode = a.MvUrbanVillage,
                    a.Phone,
                    a.ZipCode
                }).ToList(),
                RiskProfile = new
                {
                    ParticipantId = 0,
                    riskProfile.Date,
                    riskProfile.ProfileName,
                    riskProfile.TotalScore,
                    Answers = riskProfile.ParticipantRiskProfileAnswer.Select(b => new
                    {
                        ParticipantRiskProfileId = 0,
                        RiskProfileQuestionId = b.CoreRiskProfileQuestionId,
                        b.RiskProfileQuestionText,
                        RiskProfileAnswerId = b.CoreRiskProfileAnswerId,
                        b.RiskProfileAnwserText,
                        b.Score
                    }).ToList()
                },
                Investment = new
                {
                    ParticipantId = 0,
                    investment.SourceOfFundOther,
                    investment.InvestmentPurposeOther,
                    SourceOfFundCode = investment.MvSourceOfFund,
                    GrossIncomeCode = investment.MvGrossIncome,
                    InvestmentPurposeCode = investment.MvInvestmentPurpose,
                    PremiumPaymentFreqCode = investment.MvPremiumPaymentFreq,
                    investment.Premium,
                    investment.PensionAge
                },
                BankAccounts = bankAccounts.Select(a => new
                {
                    ParticipantId = 0,
                    a.AccountName,
                    a.AccountNumber,
                    BankId = a.CoreBankId,
                    Branch = a.CoreBankBranchId.ToString()
                }).ToList(),
                RepositoryFiles = repositoryFiles
            };

            var httpRequestResponse = _HttpRequestHelper.Response(
                await _HttpRequestHelper.DoRequest<ObjectResponse<ParticipantSubmitApiResponse>>(
                    httpMethod: HttpMethod.Post,
                    token: null,
                    url: $"{_ApplicationConfig.Integration.Core.ApiUrl}{_ApplicationConfig.Integration.Core.Endpoint.ParticipantSubmit}",
                    paramBody: req,
                    additionalHeaders: new Dictionary<string, string>
                    {
                        [_ApplicationConfig.Integration.Core.ApiTokenKeyName] = _ApplicationConfig.Integration.Core.ApiTokenKeyValue
                    }
                )
            );

            if (!httpRequestResponse.Succeeded && httpRequestResponse.Code == 500)
                throw new Exception(httpRequestResponse.Message, new Exception(httpRequestResponse.Description));
            else if (!httpRequestResponse.Succeeded && httpRequestResponse.Code != 500)
            {
                result.BadRequest(httpRequestResponse.GetErrorMessage());
                return result;
            }

            var addressIdentitas = addresses.Where(a => a.MvAddressType == "1").FirstOrDefault();
            var addressKantor = addresses.Where(a => a.MvAddressType == "2").FirstOrDefault();
            var addressKorespondensi = addresses.Where(a => a.MvAddressType == "3").FirstOrDefault();

            participant.CoreParticipantId = httpRequestResponse.Data.ParticipantId;
            participant.DocumentNo = httpRequestResponse.Data.ParticipantDocumentNo;
            participant.UpdatedAt = DateTime.Now;
            participant.UpdatedBy = request.UserAccountId.ToString();
            _Context.Update(participant);

            addressIdentitas.ParticipantId = participant.ParticipantId;
            addressIdentitas.CoreParticipantAddressId = httpRequestResponse.Data.ParticipantAddressIdentitasId;
            addressIdentitas.UpdatedAt = DateTime.Now;
            addressIdentitas.UpdatedBy = request.UserAccountId.ToString();
            _Context.Update(addressIdentitas);

            addressKantor.ParticipantId = participant.ParticipantId;
            addressKantor.CoreParticipantAddressId = httpRequestResponse.Data.ParticipantAddressKantorId;
            addressKantor.UpdatedAt = DateTime.Now;
            addressKantor.UpdatedBy = request.UserAccountId.ToString();
            _Context.Update(addressKantor);

            addressKorespondensi.ParticipantId = participant.ParticipantId;
            addressKorespondensi.CoreParticipantAddressId = httpRequestResponse.Data.ParticipantAddressKorespondensiId;
            addressKorespondensi.UpdatedAt = DateTime.Now;
            addressKorespondensi.UpdatedBy = request.UserAccountId.ToString();
            _Context.Update(addressKorespondensi);

            riskProfile.ParticipantId = participant.ParticipantId;
            riskProfile.CoreParticipantRiskProfileId = httpRequestResponse.Data.ParticipantRiskProfileId;
            riskProfile.UpdatedAt = DateTime.Now;
            riskProfile.UpdatedBy = request.UserAccountId.ToString();

            foreach (var item in httpRequestResponse.Data.ParticipantRiskProfileAnswerIds)
            {
                var obj = riskProfile.ParticipantRiskProfileAnswer.Where(a => a.CoreRiskProfileQuestionId == item.Key).FirstOrDefault();
                if (obj is not null)
                {
                    obj.CoreParticipantRiskProfileId = httpRequestResponse.Data.ParticipantRiskProfileId;
                    obj.CoreParticipantRiskProfileAnswerId = item.Value;
                    obj.UpdatedAt = DateTime.Now;
                    obj.UpdatedBy = request.UserAccountId.ToString();
                }
            }
            _Context.Update(riskProfile);

            investment.ParticipantId = participant.ParticipantId;
            investment.CoreParticipantInvestmentId = httpRequestResponse.Data.ParticipantInvestmentId;
            investment.UpdatedAt = DateTime.Now;
            investment.UpdatedBy = request.UserAccountId.ToString();
            _Context.Update(investment);

            foreach (var item in httpRequestResponse.Data.ParticipantBankAccountIds)
            {
                var obj = bankAccounts.Where(a => a.AccountNumber == item.Key).FirstOrDefault();
                if (obj is not null)
                {
                    obj.ParticipantId = participant.ParticipantId;
                    obj.CoreParticipantBankAccountId = item.Value;
                    obj.UpdatedAt = DateTime.Now;
                    obj.UpdatedBy = request.UserAccountId.ToString();
                }
            }
            _Context.Update(bankAccounts);

            mapUserAccountParticipant.ParticipantId = httpRequestResponse.Data.ParticipantId;
            mapUserAccountParticipant.UpdatedAt = DateTime.Now;
            mapUserAccountParticipant.UpdatedBy = request.UserAccountId.ToString();
            mapUserAccountParticipant.StatusParticipant = StatusApproval.ProcessApproval.ToString();
            _Context.Update(mapUserAccountParticipant);

            var commit = await _Context.Commit();
            if (commit.Success)
            {
                _Mediator.Enqueue($"Change Log :: {GetType().Name}", new AddChangeLogRequest(request.UserAccountId, commit.log));
                result.OK();
            }
            else
                result.Error($"Something went wrong while commit :: {commit.Message}", commit.ex.Message);
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Submit Participant");
            result.Error("Failed Submit Participant", ex.Message);
        }
        return result;
    }

    private async Task<StatusResponse> Validate(Guid participantId)
    {
        StatusResponse result = new();
        try
        {
            result.OK();
            var messages = new List<string>();

            #region Address
            var dataAddress = await _Context.Entity<Data.Model.ParticipantAddress>()
                .Where(a => a.ParticipantId == participantId)
                .AsNoTracking()
                .Select(a => new
                {
                    a.ParticipantAddressId,
                    a.MvAddressType
                })
                .ToListAsync();
            if (dataAddress.Count > 0)
            {
                if (!dataAddress.Any(a => a.MvAddressType == "1"))
                    messages.Add("Data Alamat Lengkap Belum Diisi.");

                if (!dataAddress.Any(a => a.MvAddressType == "2"))
                    messages.Add("Data Alamat Tempat Kerja Belum Diisi.");

                if (!dataAddress.Any(a => a.MvAddressType == "3"))
                    messages.Add("Data Alamat Surat Menyurat Belum Diisi.");
            }
            else
                messages.Add("Data Alamat Belum Diisi.");
            #endregion

            #region Risk Profile
            var dataRiskProfile = await _Context.Entity<Data.Model.ParticipantRiskProfile>()
                .AsNoTracking()
                .AnyAsync(a => a.ParticipantId == participantId);
            if (!dataRiskProfile)
                messages.Add("Data Penilaian Profil Resiko Investasi Belum Diisi.");
            #endregion

            #region Invest
            var dataInvest = await _Context.Entity<Data.Model.ParticipantInvestment>()
                .AsNoTracking()
                .AnyAsync(a => a.ParticipantId == participantId);
            if (!dataInvest)
                messages.Add("Data Informasi Pendanaan, Iuran Peserta dan Paket Pilihan Investasi Belum Diisi.");
            #endregion

            #region Bank
            var dataBank = await _Context.Entity<Data.Model.ParticipantBankAccount>()
                .AsNoTracking()
                .AnyAsync(a => a.ParticipantId == participantId);
            if (!dataBank)
                messages.Add("Data Informasi Rekening Bank Belum Diisi.");
            #endregion

            #region Kelengkapan Dokumen
            var fileMandatory = new List<string>
            {
                ParticipantKelengkapanDokumen.Participant_Formulir_Pendaftaran.ToString(),
                ParticipantKelengkapanDokumen.Participant_Salinan_KTP.ToString(),
                ParticipantKelengkapanDokumen.Participant_Salinan_Kartu_Keluarga.ToString(),
                ParticipantKelengkapanDokumen.Participant_Buku_Tabungan.ToString(),
                ParticipantKelengkapanDokumen.Participant_Salinan_NPWP.ToString()
            };
            var dataRepo = await _Context.Entity<Data.Model.Repository>()
                .Where(a => fileMandatory.Contains(a.Modul) && a.Code == participantId.ToString())
                .Select(a => new
                {
                    a.RepositoryId,
                    a.Code,
                    a.Modul
                })
                .AsNoTracking()
                .ToListAsync();
            if (dataRepo.Count > 0)
            {
                if (!dataRepo.Any(a => a.Modul == ParticipantKelengkapanDokumen.Participant_Formulir_Pendaftaran.ToString()))
                    messages.Add("Data File Formulir Pendaftaran Belum Diupload.");

                if (!dataRepo.Any(a => a.Modul == ParticipantKelengkapanDokumen.Participant_Salinan_KTP.ToString()))
                    messages.Add("Data File Kartu Identitas Belum Diupload.");

                if (!dataRepo.Any(a => a.Modul == ParticipantKelengkapanDokumen.Participant_Salinan_Kartu_Keluarga.ToString()))
                    messages.Add("Data File Kartu Keluarga Belum Diupload.");

                if (!dataRepo.Any(a => a.Modul == ParticipantKelengkapanDokumen.Participant_Buku_Tabungan.ToString()))
                    messages.Add("Data File Buku Tabungan Belum Diupload.");

                if (!dataRepo.Any(a => a.Modul == ParticipantKelengkapanDokumen.Participant_Salinan_NPWP.ToString()))
                    messages.Add("Data File Kartu NPWP Belum Diupload.");
            }
            else
                messages.Add("Data Kelengkapan Dokumen Belum Diisi.");
            #endregion

            if (messages.Count > 0)
                result.NotAcceptable(System.Text.Json.JsonSerializer.Serialize(messages));
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Submit Participant at Validate");
            result.Error("Failed Submit Participant at Validate", ex.Message);
        }
        return result;
    }
}
