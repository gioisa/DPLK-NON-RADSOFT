namespace Radsoft.DPLK.Front.Core.Model;

public class GetAccumulatedContributionsResponse
{
    public decimal? ParticipantContribution { get; set; }
    public decimal? EmployerContribution { get; set; }
    public decimal? VoluntaryContribution { get; set; }
    public decimal? InvestmentReturn { get; set; }
    public decimal? PensionBenefit { get; set; }
}

