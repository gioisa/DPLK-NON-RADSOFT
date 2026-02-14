using Microsoft.EntityFrameworkCore;
using Radsoft.DPLK.Front.Shared;
using System.Text;
using WkHtmlToPdfDotNet;
using WkHtmlToPdfDotNet.Contracts;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetContributionHistoryReportHandler : IRequestHandler<GetContributionHistoryReportRequest, ObjectResponse<FileModel>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IConverter _converter;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetContributionHistoryReportHandler(
        ILogger<GetContributionHistoryReportHandler> logger,
        IMediator mediator,
        IConverter converter,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _converter = converter;
        _Context = context;
    }

    public async Task<ObjectResponse<FileModel>> Handle(GetContributionHistoryReportRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<FileModel> result = new();
        try
        {
            var cultureInfo = new System.Globalization.CultureInfo("id-ID");

            #region Template
            var template = await _Context.Entity<Data.Model.DocumentTemplate>()
                .Where(a => a.Code == "CONTRIBUTION_HISTORY_REPORT" && a.Active)
                .Select(a => a.Value)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (template is null)
            {
                result.BadRequest("Template Report tidak ditemukan!");
                return result;
            }

            var logo = await _Context.Entity<Data.Model.Repository>()
                .Where(a => a.Code == "RADSOFT_LOGO")
                .Select(a => a.Base64)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            #endregion

            #region Get Data
            string fileName = string.Empty;
            string documentNo = string.Empty;
            string nip = string.Empty;
            string namaPeserta = string.Empty;
            string tanggalLahir = string.Empty;
            int usiaPensiunNormal = 55;

            string companyDocumentNo = string.Empty;
            string companyName = string.Empty;
            string companyAddress = string.Empty;

            if (request.ParticipantType == ParticipantType.Individu)
            {
                var participant = await _Context.Entity<Data.Model.Participant>()
                    .Join(
                        _Context.Entity<Data.Model.ParticipantInvestment>(),
                        a => a.ParticipantId,
                        b => b.ParticipantId,
                        (a, b) => new
                        {
                            a.CoreParticipantId,
                            a.DocumentNo,
                            a.IdCardNumber,
                            a.Name,
                            a.DateOfBirth,
                            b.PensionAge
                        }
                    )
                    .Where(a => a.CoreParticipantId == request.Id)
                    .Select(a => new
                    {
                        a.DocumentNo,
                        a.IdCardNumber,
                        a.Name,
                        a.DateOfBirth,
                        a.PensionAge
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                documentNo = participant?.DocumentNo ?? string.Empty;
                nip = participant?.IdCardNumber ?? string.Empty;
                namaPeserta = participant?.Name ?? string.Empty;
                tanggalLahir = participant?.DateOfBirth?.ToString("dd MMMM yyyy", cultureInfo) ?? string.Empty;
                usiaPensiunNormal = participant?.PensionAge ?? 55;

                fileName = $"{documentNo}-{namaPeserta}";
            }
            else if (request.ParticipantType == ParticipantType.Group && !request.IsPic)
            {
                var groupParticipantMember = await _Context.Entity<Data.Model.GroupParticipantMember>()
                    .Join(
                        _Context.Entity<Data.Model.GroupParticipant>(),
                        a => a.GroupParticipantId,
                        b => b.GroupParticipantId,
                        (a, b) => new
                        {
                            a.GroupParticipantId,
                            a.CoreGroupParticipantMemberId,
                            a.DocumentNo,
                            a.Name,
                            a.Nip,
                            a.DateOfBirth,
                            CompanyName = b.Name,
                            CompanyDocumentNo = b.DocumentNo
                        }
                    )
                    .Join(
                        _Context.Entity<Data.Model.GroupParticipantInvestment>(),
                        a => a.GroupParticipantId,
                        b => b.GroupParticipantId,
                        (a, b) => new
                        {
                            a.GroupParticipantId,
                            a.CoreGroupParticipantMemberId,
                            a.DocumentNo,
                            a.Name,
                            a.Nip,
                            a.DateOfBirth,
                            a.CompanyName,
                            a.CompanyDocumentNo,
                            b.PensionAge
                        }
                    )
                    .Join(
                        _Context.Entity<Data.Model.GroupParticipantAddress>(),
                        a => new
                        {
                            a.GroupParticipantId,
                            MvAddressType = "1"
                        },
                        b => new
                        {
                            b.GroupParticipantId,
                            b.MvAddressType
                        },
                        (a, b) => new
                        {
                            a.GroupParticipantId,
                            a.CoreGroupParticipantMemberId,
                            a.DocumentNo,
                            a.Name,
                            a.Nip,
                            a.DateOfBirth,
                            a.CompanyName,
                            a.CompanyDocumentNo,
                            a.PensionAge,
                            b.AddressLine1
                        }
                    )
                    .Where(a => a.CoreGroupParticipantMemberId == request.Id)
                    .Select(a => new
                    {
                        a.DocumentNo,
                        a.Name,
                        a.Nip,
                        a.DateOfBirth,
                        a.CompanyName,
                        a.CompanyDocumentNo,
                        a.PensionAge,
                        a.AddressLine1
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                documentNo = groupParticipantMember?.DocumentNo ?? string.Empty;
                nip = groupParticipantMember?.Nip ?? string.Empty;
                namaPeserta = groupParticipantMember?.Name ?? string.Empty;
                tanggalLahir = groupParticipantMember?.DateOfBirth?.ToString("dd MMMM yyyy", cultureInfo) ?? string.Empty;
                usiaPensiunNormal = groupParticipantMember?.PensionAge ?? 55;

                companyDocumentNo = groupParticipantMember?.CompanyDocumentNo ?? string.Empty;
                companyName = groupParticipantMember?.CompanyName ?? string.Empty;
                companyAddress = groupParticipantMember?.AddressLine1 ?? string.Empty;

                fileName = $"{documentNo}-{namaPeserta} - {companyName}";
            }
            else if (request.ParticipantType == ParticipantType.Group && request.IsPic)
            {
                var groupParticipant = await _Context.Entity<Data.Model.GroupParticipant>()
                    .Join(
                        _Context.Entity<Data.Model.GroupParticipantInvestment>(),
                        a => a.GroupParticipantId,
                        b => b.GroupParticipantId,
                        (a, b) => new
                        {
                            a.GroupParticipantId,
                            a.CoreGroupParticipantId,
                            CompanyName = a.Name,
                            CompanyDocumentNo = a.DocumentNo,
                            b.PensionAge
                        }
                    )
                    .Join(
                        _Context.Entity<Data.Model.GroupParticipantAddress>(),
                        a => new
                        {
                            a.GroupParticipantId,
                            MvAddressType = "1"
                        },
                        b => new
                        {
                            b.GroupParticipantId,
                            b.MvAddressType
                        },
                        (a, b) => new
                        {
                            a.GroupParticipantId,
                            a.CoreGroupParticipantId,
                            a.CompanyName,
                            a.CompanyDocumentNo,
                            a.PensionAge,
                            b.AddressLine1
                        }
                    )
                    .Where(a => a.CoreGroupParticipantId == request.Id)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                usiaPensiunNormal = groupParticipant?.PensionAge ?? 55;

                companyDocumentNo = groupParticipant?.CompanyDocumentNo ?? string.Empty;
                companyName = groupParticipant?.CompanyName ?? string.Empty;
                companyAddress = groupParticipant?.AddressLine1 ?? string.Empty;

                fileName = $"{companyDocumentNo}-{companyName}";
            }

            string product = string.Empty;
            if (request.ProductId.HasValue)
            {
                product = await _Context.Entity<Data.Model.Product>()
                    .Where(a => a.CoreProductId == request.ProductId.Value)
                    .Select(a => a.Name)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();
            }

            var reqContributionHistory = new GetContributionHistoryListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("participanttype", $"{request.ParticipantType}")
                ],
                Sort = new SortRequest("date", SortTypeEnum.ASC)
            };

            if (request.ParticipantType == ParticipantType.Individu || (request.ParticipantType == ParticipantType.Group && !request.IsPic))
                reqContributionHistory.Filter.Add(new FilterRequest("coreparticipantid", $"{request.Id}"));

            if (request.ParticipantType == ParticipantType.Group && request.IsPic)
            {
                reqContributionHistory.Filter.Add(new FilterRequest("additional_filter", "select_by_group_participant_id"));
                reqContributionHistory.Filter.Add(new FilterRequest("additional_value_core_group_participant_id", $"{request.Id}"));
            }

            if (request.ProductId.HasValue)
                reqContributionHistory.Filter.Add(new FilterRequest("coreproductid", $"{request.ProductId.Value}"));

            if (request.StartDate.HasValue && request.EndDate.HasValue)
                reqContributionHistory.Filter.Add(new FilterRequest("daterange", $"{request.StartDate:yyyy-MM-dd}_{request.EndDate:yyyy-MM-dd}"));

            var resContributionHistory = await _Mediator.Send(reqContributionHistory);

            string tbody = """
                <tr>
                    <td colspan="2" class="text-center fw-bold">SALDO AWAL</td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
                """;

            decimal akumulasiIuran = 0M;
            decimal totalIuranPeserta = resContributionHistory.List.Sum(a => a.NetAmount ?? 0M);
            decimal totalIuranPemberiKerja = resContributionHistory.List.Sum(a => a.EmployerNetAmount ?? 0M);


            foreach (var item in resContributionHistory.List)
            {
                var totalNetAmount = (item.NetAmount ?? 0M) + (item.EmployerNetAmount ?? 0M);
                akumulasiIuran += totalNetAmount;

                tbody += $"""
                    <tr>
                        <td class="text-center">{item.Date:dd-MMM-yy}</td>
                        <td class="text-center">{item.ContributionType.Value}</td>
                        <td class="text-right">{item.NetAmount?.ToCurrencyFormat(2) ?? string.Empty}</td>
                        <td class="text-right">{item.EmployerNetAmount?.ToCurrencyFormat(2) ?? string.Empty}</td>
                        <td class="text-right">{totalNetAmount.ToCurrencyFormat(2)}</td>
                        <td class="text-right">{akumulasiIuran.ToCurrencyFormat(2)}</td>
                    </tr>
                    """;
            }

            string startPeriode = request.StartDate.HasValue ? request.StartDate.Value.ToString("dd MMMM yyyy", cultureInfo) : resContributionHistory.List.OrderBy(a => a.Date).Select(a => a.Date.ToString("dd MMMM yyyy", cultureInfo)).FirstOrDefault();
            string endPeriode = request.EndDate.HasValue ? request.EndDate.Value.ToString("dd MMMM yyyy", cultureInfo) : resContributionHistory.List.OrderByDescending(a => a.Date).Select(a => a.Date.ToString("dd MMMM yyyy", cultureInfo)).FirstOrDefault();

            #endregion

            #region Bind Template
            template = template.Replace("[periode]", $"Periode Laporan {startPeriode} - {endPeriode}");
            template = template.Replace("[produk]", product);
            template = template.Replace("[no_dokumen]", documentNo);
            template = template.Replace("[nip]", nip);
            template = template.Replace("[nama_peserta]", namaPeserta);
            template = template.Replace("[tanggal_lahir]", tanggalLahir);
            template = template.Replace("[usia_pensiun_normal]", $"{usiaPensiunNormal}");
            template = template.Replace("[company_no_dokumen]", companyDocumentNo);
            template = template.Replace("[company_nama_peserta]", companyName);
            template = template.Replace("[company_address]", companyAddress);

            template = template.Replace("[tbody]", tbody);
            template = template.Replace("[date]", endPeriode);
            template = template.Replace("[total_iuran_peserta]", totalIuranPeserta.ToCurrencyFormat(2));
            template = template.Replace("[total_iuran_pemberi_kerja]", totalIuranPemberiKerja.ToCurrencyFormat(2));
            template = template.Replace("[total_iuran_jumlah_iuran]", akumulasiIuran.ToCurrencyFormat(2));

            template = template.Replace("[logo]", $"""<img class='' style='' src="data:image/png;base64,{logo}"/>""");
            #endregion

            #region Html To Pdf
            var document = new HtmlToPdfDocument
            {
                GlobalSettings = {
                    ColorMode = WkHtmlToPdfDotNet.ColorMode.Color,
                    Orientation = WkHtmlToPdfDotNet.Orientation.Landscape,
                    PaperSize = PaperKind.A4
                },
                Objects = {
                    new ObjectSettings
                    {
                        Encoding = Encoding.UTF8,
                        PagesCount = true,
                        HtmlContent = template,
                        WebSettings = new WebSettings
                        {
                            DefaultEncoding = "utf-8",
                            PrintMediaType = true,
                            EnableIntelligentShrinking = false
                        },
                        FooterSettings = new FooterSettings
                        {
                            FontSize = 6,
                            FontName = "Calibri",
                            Left = $"Dicetak pada tanggal\t\t: {DateTime.Now.ToString("dd MMMM yyyy", cultureInfo)}"
                        }
                    }
                }
            };

            var bytes = _converter.Convert(document);
            #endregion

            result.Data = new FileModel
            {
                Filename = $"LAPORAN RIWAYAT TRANSAKSI DPLK {fileName}.pdf",
                MimeType = "application/pdf",
                Base64 = Convert.ToBase64String(bytes)
            };
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Contribution History Report");
            result.Error("Failed Get Contribution History Report", ex.Message);
        }
        return result;
    }
}
