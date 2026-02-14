using Microsoft.EntityFrameworkCore;
using Radsoft.DPLK.Front.Shared;
using System.Text;
using WkHtmlToPdfDotNet;
using WkHtmlToPdfDotNet.Contracts;
using ScottPlot;
using LinqKit;

namespace Radsoft.DPLK.Front.Core.Query;

internal class GetPortfolioReportHandler : IRequestHandler<GetPortfolioReportRequest, ObjectResponse<FileModel>>
{
    private readonly ILogger _Logger;
    private readonly IMediator _Mediator;
    private readonly IConverter _converter;
    private readonly IUnitOfWork<ApplicationDBContext> _Context;

    public GetPortfolioReportHandler(
        ILogger<GetPortfolioReportHandler> logger,
        IMediator mediator,
        IConverter converter,
        IUnitOfWork<ApplicationDBContext> context)
    {
        _Logger = logger;
        _Mediator = mediator;
        _converter = converter;
        _Context = context;
    }

    public async Task<ObjectResponse<FileModel>> Handle(GetPortfolioReportRequest request, CancellationToken cancellationToken)
    {
        ObjectResponse<FileModel> result = new();
        try
        {
            var cultureInfo = new System.Globalization.CultureInfo("id-ID");

            #region Template
            var template = await _Context.Entity<Data.Model.DocumentTemplate>()
                .Where(a => a.Code == "PORTFOLIO_REPORT" && a.Active)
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

            string informasiFundInvestmentTbody = string.Empty;
            decimal informasiFundInvestmentTotal = 0M;
            decimal informasiFundInvestmentKepemilikanPersent = 0M;

            string totalDanaIuranTbody = string.Empty;
            decimal totalDanaIuranPeserta = 0M;
            decimal totalDanaIuranPemberiKerja = 0M;
            decimal totalDanaIuranTotal = 0M;

            string informasiPerkembanganInvestasiTbody = string.Empty;
            decimal informasiPerkembanganInvestasiTotalPembelianPerusahaan = 0M;
            decimal informasiPerkembanganInvestasiTotalPembelianIndividu = 0M;
            decimal informasiPerkembanganInvestasiTotalUnrealizedPerusahaan = 0M;
            decimal informasiPerkembanganInvestasiTotalUnrealizedIndividu = 0M;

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

            #region Informasi Kepemilikan Kategori Investasi
            var informasiFundInvesment = await _Mediator.Send(new GetPortfolioInformasiFundInvestmentRequest
            {
                Id = request.Id,
                ParticipantType = request.ParticipantType,
                IsPic = request.IsPic,
                CoreProductId = request.ProductId,
                Date = request.Date
            });

            informasiFundInvestmentTotal = informasiFundInvesment.List.Sum(a => a.TotalMarketValue);
            informasiFundInvestmentKepemilikanPersent = 0M;

            foreach (var item in informasiFundInvesment.List)
            {
                var kepemilikan = (item.TotalMarketValue / informasiFundInvestmentTotal) * 100;

                informasiFundInvestmentTbody += $"""
                    <tr>
                        <td>{item.Fund}</td>
                        <td>{item.FundType.Value}</td>
                        <td class="text-center">{item.Currency.Value}</td>
                        <td class="text-right">{item.TotalMarketValue.ToCurrencyFormat(2)}</td>
                        <td class="text-right">{kepemilikan.ToCurrencyFormat(2)}%</td>
                    </tr>
                    """;

                informasiFundInvestmentKepemilikanPersent += kepemilikan;
            }
            #endregion

            #region Total Dana Iurna
            var informasiRekening = await _Mediator.Send(new GetPortfolioInformasiRekeningRequest
            {
                Id = request.Id,
                ParticipantType = request.ParticipantType,
                IsPic = request.IsPic,
                CoreProductId = request.ProductId,
                Date = request.Date
            });

            foreach (var item in informasiRekening.List)
            {
                totalDanaIuranTbody += $"""
                    <tr>
                        <td>{item.ContributionType.Value}</td>
                        <td class="text-right">{item.NetAmount.ToCurrencyFormat(2)}</td>
                        <td class="text-right">{item.EmployerNetAmount.ToCurrencyFormat(2)}</td>
                        <td class="text-right">{item.Total.ToCurrencyFormat(2)}</td>
                    </tr>
                    """;
            }

            totalDanaIuranPeserta = informasiRekening.List.Sum(a => a.NetAmount);
            totalDanaIuranPemberiKerja = informasiRekening.List.Sum(a => a.EmployerNetAmount);
            totalDanaIuranTotal = informasiRekening.List.Sum(a => a.Total);

            #endregion

            #region Fund Position
            var reqFundPosition = new GetFundPositionListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new("participanttype", $"{request.ParticipantType}"),
                    new("status", StatusApproval.Approved.ToString())
                ],
                Sort = new()
            };

            if (request.ParticipantType == ParticipantType.Individu || (request.ParticipantType == ParticipantType.Group && !request.IsPic))
            {
                reqFundPosition.Filter.Add(new("additional_filter", "by_max_date"));
                reqFundPosition.Filter.Add(new("additional_filter_by_max_date_value", $"{request.Date:yyyy-MM-dd}"));
                reqFundPosition.Filter.Add(new("participantid", $"{request.Id}"));
            }

            if (request.ParticipantType == ParticipantType.Group && request.IsPic)
            {
                reqFundPosition.Filter.Add(new("additional_filter", "by_max_date_&&_group_participant_id"));
                reqFundPosition.Filter.Add(new("additional_filter_by_max_date_value", $"{request.Date:yyyy-MM-dd}"));
                reqFundPosition.Filter.Add(new("additional_value_core_group_participant_id", $"{request.Id}"));
            }

            if (request.ProductId.HasValue)
                reqFundPosition.Filter.Add(new("productid", $"{request.ProductId.Value}"));

            var fundPosition = await _Mediator.Send(reqFundPosition);

            foreach (var item in fundPosition.List)
            {
                informasiPerkembanganInvestasiTbody += $"""
                    <tr>
                        <td>{item.FundName}</td>
                        <td class="text-center">{item.FundCurrency}</td>
                        <td class="text-right">{item.EmployerUnit?.ToCurrencyFormat(4) ?? string.Empty}</td>
                        <td class="text-right">{item.Unit?.ToCurrencyFormat(4) ?? string.Empty}</td>
                        <td class="text-right">{item.AvgPrice?.ToCurrencyFormat(4) ?? string.Empty}</td>
                        <td class="text-right">{item.EmployerAmount?.ToCurrencyFormat(2) ?? string.Empty}</td>
                        <td class="text-right">{item.Amount?.ToCurrencyFormat(2) ?? string.Empty}</td>
                        <td class="text-right">{item.Nav?.ToCurrencyFormat(4) ?? string.Empty}</td>
                        <td class="text-right">{item.EmployerUnrealized?.ToCurrencyFormat(2) ?? string.Empty}</td>
                        <td class="text-right">{item.Unrealized?.ToCurrencyFormat(2) ?? string.Empty}</td>
                    </tr>
                    """;
            }

            informasiPerkembanganInvestasiTotalPembelianPerusahaan = fundPosition.List.Sum(a => a.EmployerAmount ?? 0M);
            informasiPerkembanganInvestasiTotalPembelianIndividu = fundPosition.List.Sum(a => a.Amount ?? 0M);
            informasiPerkembanganInvestasiTotalUnrealizedPerusahaan = fundPosition.List.Sum(a => a.EmployerUnrealized ?? 0M);
            informasiPerkembanganInvestasiTotalUnrealizedIndividu = fundPosition.List.Sum(a => a.Unrealized ?? 0M);

            #endregion
            #endregion

            #region Build Chart
            var plot = new Plot();

            var values = informasiFundInvesment.List.Select(a => decimal.ToDouble(a.TotalMarketValue)).ToArray();
            var labels = informasiFundInvesment.List.Select(a => a.Fund).ToArray();

            var slices = informasiFundInvesment.List.Select(a => new PieSlice
            {
                Value = decimal.ToDouble(a.TotalMarketValue),
                LegendText = a.Fund,
                FillColor = Color.FromHex($"#{new Random().Next(0x1000000):X6}")
            }).ToList();

            var pie = plot.Add.Pie(slices);
            var total = pie.Slices.Select(a => a.Value).Sum();

            pie.Slices.ForEach(a =>
            {
                var percentage = (a.Value / total) * 100;
                a.Label = $"{percentage:0.00}%";
                a.LabelFontSize = 12;
                a.LabelPadding = 3;
                a.LabelBackgroundColor = Colors.White;
                a.LabelBorderColor = Colors.White;
                a.FillColor = a.FillColor.WithOpacity(0.8);
            });

            pie.SliceLabelDistance = 0.5;

            plot.ShowLegend(Alignment.LowerCenter, ScottPlot.Orientation.Horizontal);
            plot.HideAxesAndGrid();
            plot.HideGrid();

            plot.Legend.Margin = new PixelPadding(0, 0, 0, -10);

            var png = plot.GetPngHtml(270, 250);
            #endregion

            #region Bind Template
            template = template.Replace("[date]", $"Per {request.Date.ToString("dd MMMM yyyy", cultureInfo)}");
            template = template.Replace("[produk]", product);
            template = template.Replace("[no_dokumen]", documentNo);
            template = template.Replace("[nip]", nip);
            template = template.Replace("[nama_peserta]", namaPeserta);
            template = template.Replace("[tanggal_lahir]", tanggalLahir);
            template = template.Replace("[usia_pensiun_normal]", $"{usiaPensiunNormal}");
            template = template.Replace("[company_no_dokumen]", companyDocumentNo);
            template = template.Replace("[company_nama_peserta]", companyName);
            template = template.Replace("[company_address]", companyAddress);

            template = template.Replace("[tbody_informasi_pengembangan_investasi]", informasiPerkembanganInvestasiTbody);
            template = template.Replace("[nab_date_1]", $"{request.Date.ToString("dd MMMM yyyy", cultureInfo)}");
            template = template.Replace("[total_nilai_pembelian_perusahaan]", informasiPerkembanganInvestasiTotalPembelianPerusahaan.ToCurrencyFormat(2));
            template = template.Replace("[total_nilai_pembelian_individu]", informasiPerkembanganInvestasiTotalPembelianIndividu.ToCurrencyFormat(2));
            template = template.Replace("[total_belum_realisasi_perusahaan]", informasiPerkembanganInvestasiTotalUnrealizedPerusahaan.ToCurrencyFormat(2));
            template = template.Replace("[total_belum_realisasi_individu]", informasiPerkembanganInvestasiTotalUnrealizedIndividu.ToCurrencyFormat(2));

            template = template.Replace("[tbody_total_dana_iuran]", totalDanaIuranTbody);
            template = template.Replace("[total_dana_iuran_peserta]", totalDanaIuranPeserta.ToCurrencyFormat(2));
            template = template.Replace("[total_dana_iuran_pemberi_kerja]", totalDanaIuranPemberiKerja.ToCurrencyFormat(2));
            template = template.Replace("[total_dana_iuran_total]", totalDanaIuranTotal.ToCurrencyFormat(2));

            template = template.Replace("[tbody_informasi_kepemilikan_kategori_investasi]", informasiFundInvestmentTbody);
            template = template.Replace("[total_informasi_kepemilikan_kategori_investasi_nab]", $"{informasiFundInvestmentTotal.ToCurrencyFormat(2)}");
            template = template.Replace("[total_informasi_kepemilikan_kategori_investasi_kepemilikan]", $"{informasiFundInvestmentKepemilikanPersent.ToCurrencyFormat(2)}%");
            template = template.Replace("[nab_date_2]", $"{request.Date.ToString("dd MMMM yyyy", cultureInfo)}");

            template = template.Replace("[chart]", png);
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
                Filename = $"LAPORAN PORTFOLIO DPLK {fileName}.pdf",
                MimeType = "application/pdf",
                Base64 = Convert.ToBase64String(bytes)
            };
            result.OK();
        }
        catch (Exception ex)
        {
            _Logger.LogError(ex, "Failed Get Portfolio Report");
            result.Error("Failed Get Portfolio Report", ex.Message);
        }
        return result;
    }
}
