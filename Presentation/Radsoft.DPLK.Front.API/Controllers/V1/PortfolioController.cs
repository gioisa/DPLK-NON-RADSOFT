using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public class PortfolioController : BaseController<PortfolioController>
{
    [HttpPost(template: "get_informasi_rekening")]
    public async Task<IActionResult> GetInformasiRekening([FromBody] GetPortfolioInformasiRekeningRequest request)
    {
        return Wrapper(await _Mediator.Send(request), request);
    }

    [HttpPost(template: "get_informasi_fund_investment")]
    public async Task<IActionResult> GetInformasiFundInvestment([FromBody] GetPortfolioInformasiFundInvestmentRequest request)
    {
        return Wrapper(await _Mediator.Send(request), request);
    }

    [HttpPost(template: "report_pdf")]
    public async Task<IActionResult> ReportPdf([FromBody] GetPortfolioReportRequest request)
    {
        return Wrapper(await _Mediator.Send(request), request);
    }
}
