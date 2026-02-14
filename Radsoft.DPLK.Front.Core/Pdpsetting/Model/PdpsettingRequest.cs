namespace Radsoft.DPLK.Front.Core.Model;

public partial class PdpsettingRequest
{
    public DateOnly EffectiveDate { get; set; }
    public long OrganizationId { get; set; }
    public PdpSettingDetail PdpSettingDetail { get; set; }

}

public class PdpSettingDetail
{
    /// <summary>
    /// pengaturan pensiun normal
    /// Usia Pensiun Normal
    /// </summary>
    public int NormalRetirementAge { get; set; }

    /// <summary>
    /// pengaturan pensiun normal
    /// Syarat Minimum Masa Kerja
    /// </summary>
    public int MinimumWorkingPeriodforRetirement { get; set; }

    /// <summary>
    /// pengaturan pembayaran sekaligus 
    /// Batas maksimum pembayaran iuran manfaat sekaligus
    /// </summary>
    public decimal MaximumAmountforLumpSum { get; set; }

    /// <summary>
    /// pengaturan pembayaran sebagian 
    /// Persentase uang muka yang boleh di bayarkan
    /// </summary>
    public decimal MaxPartialPaymentPercentAge { get; set; }

    /// <summary>
    /// pengaturan pembayaran sebagian 
    /// Akumulasi setiap interval dalam tahun
    /// </summary>
    public int PartialPaymentYearInterval { get; set; }

    /// <summary>
    /// pengaturan pembayaran sebagian 
    /// Batas Penarikan per Tahun
    /// </summary>
    public int MaxTransactionNumberforPartialPayment { get; set; }

    /// <summary>
    /// pengaturan pembayaran sebagian 
    /// Syarat Minimum Masa Kerja
    /// </summary>
    public int MinimumWorkingPeriodforPartialPayment { get; set; }

    /// <summary>
    /// pengaturan cara perhitungan masa kerja 
    /// type (normal,vbulan,hari)
    /// </summary>
    public string CalculationOfWorkingPeriodType { get; set; }

    /// <summary>
    /// pengaturan cara perhitungan masa kerja 
    /// value untuk bulan dan hari
    /// </summary>
    public int CalculationOfWorkingPeriodValue { get; set; }

    /// <summary>
    /// pengaturan life cycle fund
    /// Batas Umur Minimal
    /// </summary>
    public int LifeCycleMinimumAgeLimit { get; set; }

    /// <summary>
    /// pengaturan life cycle fund
    /// Batas Umur Maksimal
    /// </summary>
    public int LifeCycleMaximumAgeLimit { get; set; }

    /// <summary>
    /// faktor penghargaan maanfaat pasti
    /// Persentase faktor penghargaan
    /// </summary>
    public decimal RewardFactorPercentage { get; set; }

    /// <summary>
    /// pengaturan pensiun di percepat
    /// usia minimum dipercepat pseserta POJK27 (lama)
    /// </summary>
    public int EarlyRetirementMinimumAgePOJK27 { get; set; }

    /// <summary>
    /// pengaturan pensiun di percepat
    /// usia minimum dipercepat pseserta POJK60 (baru)
    /// </summary>
    public int EarlyRetirementMinimumAgePOJK60 { get; set; }

    /// <summary>
    /// pengaturan pensiun di percepat
    /// pembayaran manfaat pensiun penuh / dipotong
    /// </summary>
    public decimal EarlyRetirementPenalty { get; set; }

    /// <summary>
    /// pengaturan pensiun ditunda
    /// Batas minimum penarikan manfaat sekaligus
    /// </summary>
    public decimal MinimumWithdrawalLumpSumPostponedRetirement { get; set; }

    /// <summary>
    /// pengaturan pensiun janda/ duda
    /// Batas minimum pencairan manfaat pensiun
    /// </summary>
    public decimal MinimumWithdrawalLumpSumWidower { get; set; }

    /// <summary>
    /// pengaturan pensiun anak
    /// Batas minimum pencairan manfaat pensiun
    /// </summary>
    public decimal MinimumWithdrawalLumpSumChild { get; set; }

    /// <summary>
    /// pengaturan pensiun anak 
    /// Batas maksimum usia anak untuk pembayaran manfaat
    /// </summary>
    public int MaximumAgeLimitForChildren { get; set; }

    /// <summary>
    /// pengaturan pensiun disabilitas
    /// Manfaat pensiun dibayarkan penuh / dipotong
    /// </summary>
    public decimal DisabilitiesPenaltyValue { get; set; }

    /// <summary>
    /// pengaturan pensiun disabilitas
    /// Jenis Program Pensiun yang Diperbolehkan
    /// </summary>
    public string TypesPensionProgramsAllowed { get; set; }

    /// <summary>
    /// Pengembalian Iuran
    /// Batasan Minimum Masa Kerja Peserta
    /// </summary>
    public int MinimumWorkPeriodforContributionRefund { get; set; }

    /// <summary>
    /// Pengembalian Iuran
    /// Iuran yang dikembalikan hanya atas milik peserta
    /// </summary>
    public bool IsBenefitRefundOnlyForParticipantContribution { get; set; }

    /// <summary>
    /// Pengembalian Iuran
    /// Pembayaran Manfaat Pensiun secara penuh atau dipotong
    /// </summary>
    public decimal PenaltyforContributionRefund { get; set; }

    public int MonthlyPeriodicPayment { get; set; } 
    public int MonthlyAnnuityPeriodicPayment { get; set; } 
}

