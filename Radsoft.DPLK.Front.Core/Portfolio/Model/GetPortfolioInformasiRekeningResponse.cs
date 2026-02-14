namespace Radsoft.DPLK.Front.Core.Model;

public class GetPortfolioInformasiRekeningResponse
{
    public MasterValueReferenceModel ContributionType { get; set; }
    public decimal NetAmount { get; set; }
    public decimal EmployerNetAmount { get; set; }
    public decimal Total { get; set; }
}
