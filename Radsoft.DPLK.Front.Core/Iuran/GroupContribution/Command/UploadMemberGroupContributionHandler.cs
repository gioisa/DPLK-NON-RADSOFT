using Radsoft.DPLK.Front.Core.Command;
using Sylvan.Data.Excel;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Radsoft.DPLK.Front.Core.Iuran.GroupContribution.Command;

#region Model
public class UploadMemberGroupContributionModel
{
    public int Row { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
    public string GrossAmount { get; set; }
    public string EmployerGrossAmount { get; set; }
}
#endregion

#region Request
public class UploadMemberGroupContributionOuterRequest
{
    public Guid GroupContributionId { get; set; }
    public FileModel File { get; set; }
    public bool IsTemp { get; set; }
    public string ContributionTypeCode { get; set; }
    public string ContributionFeeTypeCode { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? RegistrationFee { get; set; }
}

public class UploadMemberGroupContributionRequest : UploadMemberGroupContributionOuterRequest, IRequest<ObjectResponse<UploadMemberGroupContributionResponse>>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
#endregion

#region Response
public class UploadMemberGroupContributionResponse
{
    public List<UploadMemberGroupContributionMemberResponse> Members { get; set; } = [];
    public List<string> ValidasiResults { get; set; } = [];
}

public class UploadMemberGroupContributionMemberResponse
{
    public Guid GroupParticipantMemberId { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? RegistrationFee { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? EmployerNetAmount { get; set; }
}
#endregion

internal class UploadMemberGroupContributionHandler : IRequestHandler<UploadMemberGroupContributionRequest, ObjectResponse<UploadMemberGroupContributionResponse>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public UploadMemberGroupContributionHandler(
        ILogger<UploadMemberGroupContributionHandler> logger,
        IMediator mediator,
        IUnitOfWork<ApplicationDBContext> context
        )
    {
        _Logger = logger;
        _Mediator = mediator;
        _Context = context;
    }

    public async Task<ObjectResponse<UploadMemberGroupContributionResponse>> Handle(UploadMemberGroupContributionRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<UploadMemberGroupContributionResponse> result = new();
        try
        {
            result.Data = new();

            List<UploadMemberGroupContributionModel> tempItems = [];
            Dictionary<int, string> dict = new()
            {
                [0] = "Nip",
                [1] = "Name",
                [2] = "GrossAmount",
                [3] = "EmployerGrossAmount"
            };

            #region Read Excel
            var fileBytes = Convert.FromBase64String(request.File.Base64);
            using (var fileStream = new MemoryStream(fileBytes))
            {
                using (var excel = ExcelDataReader.Create(fileStream, ExcelWorkbookType.ExcelXml))
                {
                    int row = 2;

                    while (await excel.ReadAsync())
                    {
                        var obj = new UploadMemberGroupContributionModel();
                        obj.Row = row++;

                        foreach (var _ in dict)
                        {
                            string value = excel.GetString(_.Key);
                            value = string.IsNullOrWhiteSpace(value) ? string.Empty : Regex.Replace(Regex.Replace(value, @"\r\n?|\n", " "), @"[ ]{2,}", " ");

                            var info = obj.GetType().GetProperty(_.Value);
                            info.SetValue(obj, value);
                        }

                        tempItems.Add(obj);
                    }
                }
            }

            if (!tempItems.Any())
            {
                result.Data.ValidasiResults.Add("Data Dalam File Excel Tidak Boleh Kosong!!.");
                result.NotAcceptable();
                return result;
            }
            #endregion

            #region Validasi
            #region Cek Kosong
            var nipKosong = tempItems.Where(_ => string.IsNullOrEmpty(_.Nip.Trim())).Select(_ => _.Row).ToList();
            if (nipKosong.Any())
                result.Data.ValidasiResults.Add($"Pada Baris {string.Join(", ", nipKosong)}. NIP Tidak Boleh Kosong.");

            var namaKosong = tempItems.Where(_ => string.IsNullOrEmpty(_.Name.Trim())).Select(_ => _.Row).ToList();
            if (namaKosong.Any())
                result.Data.ValidasiResults.Add($"Pada Baris {string.Join(", ", namaKosong)}. Nama Tidak Boleh Kosong.");

            var grossAmountKosong = tempItems.Where(_ => string.IsNullOrEmpty(_.GrossAmount.Trim())).Select(_ => _.Row).ToList();
            if (grossAmountKosong.Any())
                result.Data.ValidasiResults.Add($"Pada Baris {string.Join(", ", grossAmountKosong)}. Iuran Individu Tidak Boleh Kosong.");

            var employerGrossAmountKosong = tempItems.Where(_ => string.IsNullOrEmpty(_.EmployerGrossAmount.Trim())).Select(_ => _.Row).ToList();
            if (employerGrossAmountKosong.Any())
                result.Data.ValidasiResults.Add($"Pada Baris {string.Join(", ", employerGrossAmountKosong)}. Iuran Perusahaan Tidak Boleh Kosong.");
            #endregion

            #region Cek Type
            var grossAmountType = tempItems.Where(_ => !CheckDecimal(_.GrossAmount.Trim())).Select(_ => _.Row).ToList();
            if (grossAmountType.Any())
                result.Data.ValidasiResults.Add($"Pada Baris {string.Join(", ", grossAmountType)}. Iuran Individu Bukan Angka.");

            var employerGrossAmountType = tempItems.Where(_ => !CheckDecimal(_.EmployerGrossAmount.Trim())).Select(_ => _.Row).ToList();
            if (employerGrossAmountType.Any())
                result.Data.ValidasiResults.Add($"Pada Baris {string.Join(", ", employerGrossAmountType)}. Iuran Individu Bukan Angka.");
            #endregion

            if (result.Data.ValidasiResults.Any())
            {
                result.NotAcceptable();
                return result;
            }
            #endregion

            var nips = tempItems.Select(a => a.Nip.Trim()).ToList();
            var groupParticipantMembers = await _Context.Entity<Data.Model.GroupParticipantMember>()
                .Where(a => nips.Contains(a.Nip.Trim()))
                .Select(a => new
                {
                    a.GroupParticipantMemberId,
                    a.Nip,
                    a.Name
                })
                .AsNoTracking()
                .ToListAsync();

            var checks = tempItems.Where(a => !groupParticipantMembers.Any(b => b.Nip.Trim() == a.Nip.Trim())).ToList();
            if (checks.Count > 0)
            {

                var li = checks.Select(a => $"<li>{a.Nip}</li>").ToList();
                result.Data.ValidasiResults.Add($"Member dengan NIP berikut tidak terdaftar, harap pastikan NIP sudah benar!</br><ol style='list-style: disc !important;'>{string.Join("", li)}</ol>");
                result.NotAcceptable();
                return result;
            }

            List<UploadMemberGroupContributionMemberResponse> members = [.. tempItems
                .Join(
                    groupParticipantMembers,
                    a => a.Nip.Trim(),
                    b => b.Nip.Trim(),
                    (a, b) => new UploadMemberGroupContributionMemberResponse
                    {
                        GroupParticipantMemberId = b.GroupParticipantMemberId,
                        Nip = b.Nip,
                        Name = b.Name,
                        GrossAmount = decimal.Parse(a.GrossAmount),
                        EmployerGrossAmount = decimal.Parse(a.EmployerGrossAmount)
                    }
                )];

            foreach (var item in members)
            {
                decimal grossAmount = item.GrossAmount ?? 0M;
                decimal employerGrossAmount = item.EmployerGrossAmount ?? 0M;
                decimal netAmount = 0M;
                decimal employerNetAmount = 0M;
                decimal contributionFeeAmount = request.ContributionFeeValue ?? 0M;
                decimal regisFee = request.ContributionTypeCode == "1" ? (request.RegistrationFee ?? 0M) : 0M;
                decimal contributionFee = request.ContributionFeeValue ?? 0M;

                if (request.ContributionFeeTypeCode == "1")
                {
                    contributionFee = contributionFeeAmount;

                    netAmount = grossAmount - ((grossAmount / (grossAmount + employerGrossAmount)) * (contributionFee + regisFee));
                    employerNetAmount = employerGrossAmount - ((employerGrossAmount / (grossAmount + employerGrossAmount)) * (contributionFee + regisFee));
                }
                else if (request.ContributionFeeTypeCode == "2")
                {
                    decimal registrationFeeAmount = (grossAmount / (grossAmount + employerGrossAmount)) * regisFee;
                    decimal employerRegistrationFeeAmount = (employerGrossAmount / (grossAmount + employerGrossAmount)) * regisFee;

                    decimal contributionFeePercent = grossAmount * (contributionFee / 100);
                    decimal groupContributionFeePercent = employerGrossAmount * (contributionFee / 100);

                    contributionFeeAmount = contributionFeePercent + groupContributionFeePercent;

                    netAmount = (grossAmount - contributionFeePercent) - registrationFeeAmount;
                    employerNetAmount = (employerGrossAmount - groupContributionFeePercent) - employerRegistrationFeeAmount;
                }

                item.ContributionFeeValue = contributionFeeAmount;
                item.RegistrationFee = regisFee;
                item.NetAmount = netAmount;
                item.EmployerNetAmount = employerNetAmount;
            }

            if (request.IsTemp)
            {
                result.Data.Members = members;
                result.OK();
                return result;
            }
            else
            {
                List<Data.Model.GroupContributionMember> data = [.. members
                    .Join(
                        groupParticipantMembers,
                        a => a.Nip.Trim(),
                        b => b.Nip.Trim(),
                        (a, b) => new Data.Model.GroupContributionMember
                        {
                            CreatedAt = DateTime.Now,
                            CreatedBy = request.UserAccountId.ToString(),
                            GroupContributionId = request.GroupContributionId,
                            GroupParticipantMemberId = b.GroupParticipantMemberId,
                            GrossAmount = a.GrossAmount,
                            EmployerGrossAmount = a.EmployerGrossAmount,
                            ContributionFeeValue = a.ContributionFeeValue,
                            RegistrationFee = a.RegistrationFee,
                            NetAmount = a.NetAmount,
                            EmployerNetAmount = a.EmployerNetAmount
                        }
                    )];

                _Context.Add(data);

                var commit = await _Context.Commit();
                if (commit.Success)
                {
                    await _Mediator.Send(new UpdateAmountGroupContributionRequest
                    {
                        Id = request.GroupContributionId,
                        UserAccountId = request.UserAccountId
                    });
                    result.OK();
                }
                else
                    result.Error("Error While Commit", commit.ex?.ToString() ?? "-");

                return result;
            }
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Something went wrong at Upload Iuran Member");
            result.Error("Something went wrong at Upload Iuran Member", ex.Message);
        }
        return result;
    }

    private bool CheckDecimal(string value)
    {
        bool result = true;
        try
        {
            if (!decimal.TryParse(value, out decimal intResult))
                result = false;
        }
        catch
        {
            result = false;
        }
        return result;
    }
}
