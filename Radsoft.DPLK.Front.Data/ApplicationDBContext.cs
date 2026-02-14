using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Radsoft.DPLK.Front.Data.Model;
using ChangeLog = Radsoft.DPLK.Front.Data.Model.ChangeLog;

namespace Radsoft.DPLK.Front.Data;

public partial class ApplicationDBContext : DbContext
{
        public virtual DbSet<Actuarial> Actuarial { get; set; }
        public virtual DbSet<ApiLog> ApiLog { get; set; }
        public virtual DbSet<Bank> Bank { get; set; }
        public virtual DbSet<BankBranch> BankBranch { get; set; }
        public virtual DbSet<BenefitPayment> BenefitPayment { get; set; }
        public virtual DbSet<BenefitPaymentBeneficiary> BenefitPaymentBeneficiary { get; set; }
        public virtual DbSet<CashRef> CashRef { get; set; }
        public virtual DbSet<ChangeLog> ChangeLog { get; set; }
        public virtual DbSet<ChangeLogProperty> ChangeLogProperty { get; set; }
        public virtual DbSet<Config> Config { get; set; }
        public virtual DbSet<ContributionHistory> ContributionHistory { get; set; }
        public virtual DbSet<DocumentPayment> DocumentPayment { get; set; }
        public virtual DbSet<DocumentTemplate> DocumentTemplate { get; set; }
        public virtual DbSet<Fund> Fund { get; set; }
        public virtual DbSet<FundPosition> FundPosition { get; set; }
        public virtual DbSet<GroupContribution> GroupContribution { get; set; }
        public virtual DbSet<GroupContributionMember> GroupContributionMember { get; set; }
        public virtual DbSet<GroupContributionPaymentCode> GroupContributionPaymentCode { get; set; }
        public virtual DbSet<GroupParticipant> GroupParticipant { get; set; }
        public virtual DbSet<GroupParticipantAddress> GroupParticipantAddress { get; set; }
        public virtual DbSet<GroupParticipantBeneficiary> GroupParticipantBeneficiary { get; set; }
        public virtual DbSet<GroupParticipantBod> GroupParticipantBod { get; set; }
        public virtual DbSet<GroupParticipantInvestment> GroupParticipantInvestment { get; set; }
        public virtual DbSet<GroupParticipantMember> GroupParticipantMember { get; set; }
        public virtual DbSet<GroupParticipantMemberBeneficiary> GroupParticipantMemberBeneficiary { get; set; }
        public virtual DbSet<GroupParticipantMemberRiskProfile> GroupParticipantMemberRiskProfile { get; set; }
        public virtual DbSet<GroupParticipantMemberRiskProfileAnswer> GroupParticipantMemberRiskProfileAnswer { get; set; }
        public virtual DbSet<GroupParticipantPic> GroupParticipantPic { get; set; }
        public virtual DbSet<GroupParticipantRiskProfile> GroupParticipantRiskProfile { get; set; }
        public virtual DbSet<GroupParticipantRiskProfileAnswer> GroupParticipantRiskProfileAnswer { get; set; }
        public virtual DbSet<GroupParticipantShareholder> GroupParticipantShareholder { get; set; }
        public virtual DbSet<InsuranceCompanies> InsuranceCompanies { get; set; }
        public virtual DbSet<InvestmentTransfer> InvestmentTransfer { get; set; }
        public virtual DbSet<InvestmentTransferItem> InvestmentTransferItem { get; set; }
        public virtual DbSet<MapUserAccountParticipant> MapUserAccountParticipant { get; set; }
        public virtual DbSet<MappingFund> MappingFund { get; set; }
        public virtual DbSet<MappingFundItem> MappingFundItem { get; set; }
        public virtual DbSet<MappingFundMember> MappingFundMember { get; set; }
        public virtual DbSet<MappingFundMemberItem> MappingFundMemberItem { get; set; }
        public virtual DbSet<MasterValue> MasterValue { get; set; }
        public virtual DbSet<News> News { get; set; }
        public virtual DbSet<Organization> Organization { get; set; }
        public virtual DbSet<Participant> Participant { get; set; }
        public virtual DbSet<ParticipantAddress> ParticipantAddress { get; set; }
        public virtual DbSet<ParticipantBankAccount> ParticipantBankAccount { get; set; }
        public virtual DbSet<ParticipantBeneficiary> ParticipantBeneficiary { get; set; }
        public virtual DbSet<ParticipantChangeRequest> ParticipantChangeRequest { get; set; }
        public virtual DbSet<ParticipantInvestment> ParticipantInvestment { get; set; }
        public virtual DbSet<ParticipantRiskProfile> ParticipantRiskProfile { get; set; }
        public virtual DbSet<ParticipantRiskProfileAnswer> ParticipantRiskProfileAnswer { get; set; }
        public virtual DbSet<Pdpsetting> Pdpsetting { get; set; }
        public virtual DbSet<PdpsettingDetail> PdpsettingDetail { get; set; }
        public virtual DbSet<PhDpsetting> PhDpsetting { get; set; }
        public virtual DbSet<Pph21ProgressiveRate> Pph21ProgressiveRate { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<PtkpstatusSetting> PtkpstatusSetting { get; set; }
        public virtual DbSet<Repository> Repository { get; set; }
        public virtual DbSet<RiskProfileAnswer> RiskProfileAnswer { get; set; }
        public virtual DbSet<RiskProfileQuestion> RiskProfileQuestion { get; set; }
        public virtual DbSet<RiskProfileScoring> RiskProfileScoring { get; set; }
        public virtual DbSet<TaxSetting> TaxSetting { get; set; }
        public virtual DbSet<UserAccount> UserAccount { get; set; }
        public virtual DbSet<UserActivity> UserActivity { get; set; }
        public virtual DbSet<UserPassword> UserPassword { get; set; }
        public virtual DbSet<UserRegistration> UserRegistration { get; set; }

        public ApplicationDBContext()
        {
        }

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Actuarial>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Actuarial" ) );

                entity.Property(e => e.ActuarialId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.MvActuarialParticipantType).HasMaxLength(20);

                entity.Property(e => e.MvActuarialType).HasMaxLength(20);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Value).HasColumnType("decimal(14, 4)");
            });

            modelBuilder.Entity<ApiLog>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ApiLog" ) );

                entity.ToTable("ApiLog", "log");

                entity.Property(e => e.ApiLogId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.EndPoint)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Request).IsRequired();

                entity.Property(e => e.Response).IsRequired();

                entity.HasOne(d => d.UserAccount)
                    .WithMany(p => p.ApiLog)
                    .HasForeignKey(d => d.UserAccountId)
                    .HasConstraintName("ApiLog_FK_UserAccount");
            });

            modelBuilder.Entity<Bank>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Bank" ) );

                entity.Property(e => e.BankId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Name).HasMaxLength(100);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<BankBranch>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_BankBranch" ) );

                entity.Property(e => e.BankBranchId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AddressLine).HasMaxLength(500);

                entity.Property(e => e.Attn1).HasMaxLength(200);

                entity.Property(e => e.Attn2).HasMaxLength(200);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Email1).HasMaxLength(50);

                entity.Property(e => e.Email2).HasMaxLength(50);

                entity.Property(e => e.Fax1).HasMaxLength(50);

                entity.Property(e => e.Fax2).HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Phone1).HasMaxLength(50);

                entity.Property(e => e.Phone2).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<BenefitPayment>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_BenefitPayment" ) );

                entity.Property(e => e.BenefitPaymentId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AddressLine).HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.District).HasMaxLength(100);

                entity.Property(e => e.DocumentNo).HasMaxLength(50);

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.EmployerName).HasMaxLength(200);

                entity.Property(e => e.MobilePhone).HasMaxLength(20);

                entity.Property(e => e.Municipal).HasMaxLength(100);

                entity.Property(e => e.MvActuarialParticipantType).HasMaxLength(20);

                entity.Property(e => e.MvPensionBenefitType).HasMaxLength(20);

                entity.Property(e => e.Name).HasMaxLength(200);

                entity.Property(e => e.ParticipantType).HasMaxLength(20);

                entity.Property(e => e.PreviousRetirementType).HasMaxLength(100);

                entity.Property(e => e.Province).HasMaxLength(100);

                entity.Property(e => e.RetirementDecreeNumber).HasMaxLength(100);

                entity.Property(e => e.Rt).HasMaxLength(3);

                entity.Property(e => e.Rw).HasMaxLength(3);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.Tin).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.UrbanVillage).HasMaxLength(100);

                entity.Property(e => e.ZipCode).HasMaxLength(10);
            });

            modelBuilder.Entity<BenefitPaymentBeneficiary>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_BenefitPaymentBeneficiary" ) );

                entity.Property(e => e.BenefitPaymentBeneficiaryId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AddressLine).HasMaxLength(500);

                entity.Property(e => e.BankAccountName).HasMaxLength(200);

                entity.Property(e => e.BankAccountNumber).HasMaxLength(20);

                entity.Property(e => e.BankBranchName).HasMaxLength(200);

                entity.Property(e => e.BankName).HasMaxLength(200);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.CurrentFactor).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.District).HasMaxLength(100);

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.EmployerContribution).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.IdCardNumber).HasMaxLength(20);

                entity.Property(e => e.InvestmentReturn).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.LumpSumAmount).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.LumpSumFactor).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.LumpSumPensionDeduction).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.LumpSumPercentage).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.MobilePhone).HasMaxLength(20);

                entity.Property(e => e.MonthlyPensionBenefit).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.Municipal).HasMaxLength(100);

                entity.Property(e => e.MvBeneficiaryRelation).HasMaxLength(20);

                entity.Property(e => e.Name).HasMaxLength(200);

                entity.Property(e => e.ParticipantContribution).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.ParticipantType).HasMaxLength(20);

                entity.Property(e => e.PaymentMethodType).HasMaxLength(20);

                entity.Property(e => e.PensionBenefit).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.PensionBenefitDeduction).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.PeriodicAmountPerMonth).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.PeriodicPaymentType).HasMaxLength(20);

                entity.Property(e => e.PeriodicPensionDeduction).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.PeriodicPercentage).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.PhDp)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("PhDP");

                entity.Property(e => e.Province).HasMaxLength(100);

                entity.Property(e => e.PtkpstatusId).HasColumnName("PTKPStatusId");

                entity.Property(e => e.Relation).HasMaxLength(50);

                entity.Property(e => e.RewardFactor).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.Rt).HasMaxLength(3);

                entity.Property(e => e.Rw).HasMaxLength(3);

                entity.Property(e => e.Tin).HasMaxLength(20);

                entity.Property(e => e.TotalLumpSumPensionBenefit).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.TotalPensionBenefit).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.TotalPeriodicPensionBenefit).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.UrbanVillage).HasMaxLength(100);

                entity.Property(e => e.VoluntaryContribution).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.ZipCode).HasMaxLength(10);
            });

            modelBuilder.Entity<CashRef>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_CashRef" ) );

                entity.Property(e => e.CashRefId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.BankAccountName).HasMaxLength(200);

                entity.Property(e => e.BankAccountNumber).HasMaxLength(20);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.MvCurrency).HasMaxLength(20);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<ChangeLog>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ChangeLog" ) );

                entity.ToTable("ChangeLog", "log");

                entity.Property(e => e.ChangeLogId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.PrimaryKey)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.TableName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.HasOne(d => d.UserAccount)
                    .WithMany(p => p.ChangeLog)
                    .HasForeignKey(d => d.UserAccountId)
                    .HasConstraintName("ChangeLog_FK_UserAccount");
            });

            modelBuilder.Entity<ChangeLogProperty>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ChangeLogProperty" ) );

                entity.ToTable("ChangeLogProperty", "log");

                entity.Property(e => e.ChangeLogPropertyId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.NewValue)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.OldValue).IsUnicode(false);

                entity.Property(e => e.Property)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.ChangeLog)
                    .WithMany(p => p.ChangeLogProperty)
                    .HasForeignKey(d => d.ChangeLogId)
                    .HasConstraintName("ChangeLogProperty_FK_ChangeLog");
            });

            modelBuilder.Entity<Config>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Config" ) );

                entity.ToTable("Config", "general");

                entity.Property(e => e.ConfigId)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Category)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<ContributionHistory>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ContributionHistory" ) );

                entity.Property(e => e.ContributionHistoryId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.BankInformation)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.ContributionFee).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.EmployerGrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.EmployerNetAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.GrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.MvContributionFeeType).HasMaxLength(20);

                entity.Property(e => e.MvContributionType).HasMaxLength(20);

                entity.Property(e => e.NetAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.ParticipantType)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.RegistrationFee).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<DocumentPayment>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_DocumentPayment" ) );

                entity.ToTable("DocumentPayment", "general");

                entity.Property(e => e.DocumentPaymentId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Description)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.FileExtension)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.MasterValueCode)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.MasterValueText)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<DocumentTemplate>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_DocumentTemplate" ) );

                entity.ToTable("DocumentTemplate", "general");

                entity.Property(e => e.DocumentTemplateId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Subject)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Fund>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Fund" ) );

                entity.Property(e => e.FundId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.FundCode).HasMaxLength(20);

                entity.Property(e => e.MvCurrency).HasMaxLength(20);

                entity.Property(e => e.MvFundType).HasMaxLength(20);

                entity.Property(e => e.MvRiskAppetite).HasMaxLength(20);

                entity.Property(e => e.Name).HasMaxLength(100);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<FundPosition>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_FundPosition" ) );

                entity.Property(e => e.FundPositionId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Amount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.AvgPrice).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.EmployerAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.EmployerMarketValue).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.EmployerUnit).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.EmployerUnrealized).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.MarketValue).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.Nav).HasColumnType("decimal(18, 8)");

                entity.Property(e => e.ParticipantType).HasMaxLength(20);

                entity.Property(e => e.SourceOfFundType).HasMaxLength(20);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.Unit).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.Unrealized).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<GroupContribution>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupContribution" ) );

                entity.Property(e => e.GroupContributionId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.MvContributionFeeType)
                    .HasMaxLength(20)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.MvContributionType).HasMaxLength(20);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.TotalContributionFeeValue).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TotalEmployerGrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TotalEmployerNetAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TotalGrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TotalNetAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TotalRegistrationFee).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.GroupContributionPaymentCode)
                    .WithMany(p => p.GroupContribution)
                    .HasForeignKey(d => d.GroupContributionPaymentCodeId)
                    .HasConstraintName("GroupContribution_FK_GroupContributionPaymentCode");

                entity.HasOne(d => d.GroupParticipant)
                    .WithMany(p => p.GroupContribution)
                    .HasForeignKey(d => d.GroupParticipantId)
                    .HasConstraintName("GroupContribution_FK_GroupParticipant");
            });

            modelBuilder.Entity<GroupContributionMember>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupContributionMember" ) );

                entity.Property(e => e.GroupContributionMemberId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.ContributionFeeValue).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.EmployerGrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.EmployerNetAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.GrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.NetAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.RegistrationFee).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.GroupContribution)
                    .WithMany(p => p.GroupContributionMember)
                    .HasForeignKey(d => d.GroupContributionId)
                    .HasConstraintName("GroupContributionMember_FK_GroupContribution");

                entity.HasOne(d => d.GroupParticipantMember)
                    .WithMany(p => p.GroupContributionMember)
                    .HasForeignKey(d => d.GroupParticipantMemberId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("GroupContributionMember_FK_GroupParticipantMember");
            });

            modelBuilder.Entity<GroupContributionPaymentCode>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupContributionPaymentCode" ) );

                entity.Property(e => e.GroupContributionPaymentCodeId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.PaymentCode).HasMaxLength(20);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.TotalGrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.GroupParticipant)
                    .WithMany(p => p.GroupContributionPaymentCode)
                    .HasForeignKey(d => d.GroupParticipantId)
                    .HasConstraintName("GroupContributionPaymentCode_FK_GroupParticipant");
            });

            modelBuilder.Entity<GroupParticipant>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipant" ) );

                entity.Property(e => e.GroupParticipantId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.DocumentNo).HasMaxLength(50);

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.EstDeedNo).HasMaxLength(50);

                entity.Property(e => e.LicenseNo).HasMaxLength(50);

                entity.Property(e => e.MvCompanyAsset).HasMaxLength(20);

                entity.Property(e => e.MvTypeOfEntity).HasMaxLength(20);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.NotaryName).HasMaxLength(100);

                entity.Property(e => e.Tin).HasMaxLength(20);

                entity.Property(e => e.TypeOfEntityOther).HasMaxLength(100);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<GroupParticipantAddress>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantAddress" ) );

                entity.Property(e => e.GroupParticipantAddressId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AddressLine1).HasMaxLength(200);

                entity.Property(e => e.AddressLine2).HasMaxLength(200);

                entity.Property(e => e.AddressLine3).HasMaxLength(200);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Fax).HasMaxLength(100);

                entity.Property(e => e.MvAddressType).HasMaxLength(20);

                entity.Property(e => e.MvDistrict).HasMaxLength(20);

                entity.Property(e => e.MvMunicipal).HasMaxLength(20);

                entity.Property(e => e.MvProvince).HasMaxLength(20);

                entity.Property(e => e.MvUrbanVillage).HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(100);

                entity.Property(e => e.Rt).HasMaxLength(3);

                entity.Property(e => e.Rw).HasMaxLength(3);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.Property(e => e.ZipCode).HasMaxLength(10);
            });

            modelBuilder.Entity<GroupParticipantBeneficiary>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantBeneficiary" ) );

                entity.Property(e => e.GroupParticipantBeneficiaryId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<GroupParticipantBod>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantBod" ) );

                entity.Property(e => e.GroupParticipantBodId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.MvCitizenship).HasMaxLength(20);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Title).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<GroupParticipantInvestment>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantInvestment" ) );

                entity.Property(e => e.GroupParticipantInvestmentId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.EmployerPremium).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.MvEmployerPremiumType).HasMaxLength(20);

                entity.Property(e => e.MvPremiumPaymentFreq).HasMaxLength(20);

                entity.Property(e => e.MvPremiumType).HasMaxLength(20);

                entity.Property(e => e.Premium).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<GroupParticipantMember>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantMember" ) );

                entity.Property(e => e.GroupParticipantMemberId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AddressLine1).HasMaxLength(200);

                entity.Property(e => e.BankAccountName).HasMaxLength(200);

                entity.Property(e => e.BankAccountNumber).HasMaxLength(20);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DateOfBirth).HasColumnType("datetime");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.DocumentNo).HasMaxLength(50);

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.IdCardNumber).HasMaxLength(20);

                entity.Property(e => e.MobilePhone).HasMaxLength(20);

                entity.Property(e => e.MvDistrict).HasMaxLength(20);

                entity.Property(e => e.MvGender).HasMaxLength(20);

                entity.Property(e => e.MvGrade).HasMaxLength(20);

                entity.Property(e => e.MvMunicipal).HasMaxLength(20);

                entity.Property(e => e.MvPosition).HasMaxLength(20);

                entity.Property(e => e.MvProvince).HasMaxLength(20);

                entity.Property(e => e.MvUrbanVillage).HasMaxLength(20);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Nip).HasMaxLength(20);

                entity.Property(e => e.ParticipantStatus).HasMaxLength(20);

                entity.Property(e => e.PlaceOfBirth).HasMaxLength(200);

                entity.Property(e => e.Rt).HasMaxLength(3);

                entity.Property(e => e.Rw).HasMaxLength(3);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.Tin).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.Property(e => e.ZipCode).HasMaxLength(10);
            });

            modelBuilder.Entity<GroupParticipantMemberBeneficiary>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantMemberBeneficiary" ) );

                entity.Property(e => e.GroupParticipantMemberBeneficiaryId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DateOfBirth).HasColumnType("datetime");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.IdNumber).HasMaxLength(20);

                entity.Property(e => e.MvBeneficiaryRelation).HasMaxLength(20);

                entity.Property(e => e.Name).HasMaxLength(200);

                entity.Property(e => e.PlaceOfBirth).HasMaxLength(200);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.GroupParticipantMember)
                    .WithMany(p => p.GroupParticipantMemberBeneficiary)
                    .HasForeignKey(d => d.GroupParticipantMemberId)
                    .HasConstraintName("GroupParticipantMemberBeneficiary_FK_GroupParticipantMember");
            });

            modelBuilder.Entity<GroupParticipantMemberRiskProfile>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantMemberRiskProfile" ) );

                entity.Property(e => e.GroupParticipantMemberRiskProfileId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.ProfileName).HasMaxLength(100);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.HasOne(d => d.GroupParticipantMember)
                    .WithMany(p => p.GroupParticipantMemberRiskProfile)
                    .HasForeignKey(d => d.GroupParticipantMemberId)
                    .HasConstraintName("GroupParticipantMemberRiskProfile_FK_GroupParticipantMember");
            });

            modelBuilder.Entity<GroupParticipantMemberRiskProfileAnswer>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantMemberRiskProfileAnswer" ) );

                entity.Property(e => e.GroupParticipantMemberRiskProfileAnswerId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.RiskProfileAnwserText).HasMaxLength(500);

                entity.Property(e => e.RiskProfileQuestionText).HasMaxLength(500);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.HasOne(d => d.GroupParticipantMemberRiskProfile)
                    .WithMany(p => p.GroupParticipantMemberRiskProfileAnswer)
                    .HasForeignKey(d => d.GroupParticipantMemberRiskProfileId)
                    .HasConstraintName("GroupParticipantMemberRiskProfileAnswer_FK_GroupParticipantMemberRiskProfile");
            });

            modelBuilder.Entity<GroupParticipantPic>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantPic" ) );

                entity.Property(e => e.GroupParticipantPicId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Nip).HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(50);

                entity.Property(e => e.Title).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<GroupParticipantRiskProfile>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantRiskProfile" ) );

                entity.Property(e => e.GroupParticipantRiskProfileId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.ProfileName).HasMaxLength(100);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<GroupParticipantRiskProfileAnswer>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantRiskProfileAnswer" ) );

                entity.Property(e => e.GroupParticipantRiskProfileAnswerId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.RiskProfileAnwserText).HasMaxLength(500);

                entity.Property(e => e.RiskProfileQuestionText).HasMaxLength(500);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.HasOne(d => d.GroupParticipantRiskProfile)
                    .WithMany(p => p.GroupParticipantRiskProfileAnswer)
                    .HasForeignKey(d => d.GroupParticipantRiskProfileId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("GroupParticipantRiskProfileAnswer_FK_GroupParticipantRiskProfile");
            });

            modelBuilder.Entity<GroupParticipantShareholder>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_GroupParticipantShareholder" ) );

                entity.Property(e => e.GroupParticipantShareholderId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<InsuranceCompanies>(entity =>
            {
                entity.HasKey(e => e.InsuranceCompanyId)
                    .HasName("InsuranceCompanies_PK");

                entity.ToTable(e => e.HasTrigger ( "Trig_InsuranceCompanies" ) );

                entity.Property(e => e.InsuranceCompanyId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AccountHolderName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AccountNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasColumnType("text");

                entity.Property(e => e.BankBranch)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.BusinessLicenseNumber)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CompanyName)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.TaxNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<InvestmentTransfer>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_InvestmentTransfer" ) );

                entity.Property(e => e.InvestmentTransferId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AddressLine1).HasMaxLength(200);

                entity.Property(e => e.AddressLine2).HasMaxLength(200);

                entity.Property(e => e.AddressLine3).HasMaxLength(200);

                entity.Property(e => e.AuthorizedOfficerName1).HasMaxLength(50);

                entity.Property(e => e.AuthorizedOfficerName2).HasMaxLength(50);

                entity.Property(e => e.AuthorizedOfficerName3).HasMaxLength(50);

                entity.Property(e => e.AuthorizedOfficerPosition1).HasMaxLength(50);

                entity.Property(e => e.AuthorizedOfficerPosition2).HasMaxLength(50);

                entity.Property(e => e.AuthorizedOfficerPosition3).HasMaxLength(50);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DateOfBirth).HasColumnType("datetime");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.DocumentNo).HasMaxLength(50);

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.IdCardNumber).HasMaxLength(20);

                entity.Property(e => e.MobilePhone).HasMaxLength(20);

                entity.Property(e => e.MothersMaidenName).HasMaxLength(200);

                entity.Property(e => e.MvAddressType).HasMaxLength(20);

                entity.Property(e => e.MvDistrict).HasMaxLength(20);

                entity.Property(e => e.MvGender).HasMaxLength(20);

                entity.Property(e => e.MvMunicipal).HasMaxLength(20);

                entity.Property(e => e.MvPlaceOfBirthProvince).HasMaxLength(20);

                entity.Property(e => e.MvProvince).HasMaxLength(20);

                entity.Property(e => e.MvReligion).HasMaxLength(20);

                entity.Property(e => e.MvUrbanVillage).HasMaxLength(20);

                entity.Property(e => e.Name).HasMaxLength(200);

                entity.Property(e => e.ParticipantDocumentNo).HasMaxLength(50);

                entity.Property(e => e.ParticipantType).HasMaxLength(20);

                entity.Property(e => e.PlaceOfBirth).HasMaxLength(200);

                entity.Property(e => e.Rt).HasMaxLength(3);

                entity.Property(e => e.Rw).HasMaxLength(3);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.TransferFeeAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TransferValueBaseType).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.ZipCode).HasMaxLength(10);
            });

            modelBuilder.Entity<InvestmentTransferItem>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_InvestmentTransferItem" ) );

                entity.Property(e => e.InvestmentTransferItemId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.EmployerUnit).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.EmployerUnitMaxLimit).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.GrossAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.GrossAmountMaxLimit).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.NetAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TransferFeeAmount).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.Unit).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.UnitMaxLimit).HasColumnType("decimal(28, 8)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.InvestmentTransfer)
                    .WithMany(p => p.InvestmentTransferItem)
                    .HasForeignKey(d => d.InvestmentTransferId)
                    .HasConstraintName("InvestmentTransferItem_FK_InvestmentTransfer");
            });

            modelBuilder.Entity<MapUserAccountParticipant>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_MapUserAccountParticipant" ) );

                entity.ToTable("MapUserAccountParticipant", "identity");

                entity.HasIndex(e => e.UserAccountId, "UserParticipant_UK_UserAccount")
                    .IsUnique();

                entity.Property(e => e.MapUserAccountParticipantId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.ParticipantType)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.StatusParticipant)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.UserAccount)
                    .WithOne(p => p.MapUserAccountParticipant)
                    .HasForeignKey<MapUserAccountParticipant>(d => d.UserAccountId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("UserParticipant_FK_UserAccount");
            });

            modelBuilder.Entity<MappingFund>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_MappingFund" ) );

                entity.Property(e => e.MappingFundId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.MvRiskAppetite).HasMaxLength(20);

                entity.Property(e => e.ParticipantType).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<MappingFundItem>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_MappingFundItem" ) );

                entity.Property(e => e.MappingFundItemId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.MappingFund)
                    .WithMany(p => p.MappingFundItem)
                    .HasForeignKey(d => d.MappingFundId)
                    .HasConstraintName("MappingFundItem_FK_MappingFund");
            });

            modelBuilder.Entity<MappingFundMember>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_MappingFundMember" ) );

                entity.Property(e => e.MappingFundMemberId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.MappingFund)
                    .WithMany(p => p.MappingFundMember)
                    .HasForeignKey(d => d.MappingFundId)
                    .HasConstraintName("MappingFundMember_FK_MappingFund");
            });

            modelBuilder.Entity<MappingFundMemberItem>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_MappingFundMemberItem" ) );

                entity.Property(e => e.MappingFundMemberItemId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.HasOne(d => d.MappingFundMember)
                    .WithMany(p => p.MappingFundMemberItem)
                    .HasForeignKey(d => d.MappingFundMemberId)
                    .HasConstraintName("MappingFundMemberItem_FK_MappingFundMember");
            });

            modelBuilder.Entity<MasterValue>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_MasterValue" ) );

                entity.HasIndex(e => e.Type, "MasterValue_IX");

                entity.Property(e => e.MasterValueId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.IsDeleted).HasDefaultValue(false);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.V1).HasMaxLength(200);

                entity.Property(e => e.V2).HasMaxLength(200);

                entity.Property(e => e.V3).HasMaxLength(200);

                entity.Property(e => e.V4).HasMaxLength(200);

                entity.Property(e => e.V5).HasMaxLength(200);
            });

            modelBuilder.Entity<News>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_News" ) );

                entity.ToTable("News", "general");

                entity.Property(e => e.NewsId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Content)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.ExpiredAt).HasColumnType("datetime");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<Organization>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Organization" ) );

                entity.Property(e => e.OrganizationId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Email).HasMaxLength(100);

                entity.Property(e => e.EstDeedNo).HasMaxLength(50);

                entity.Property(e => e.LicenseNo).HasMaxLength(50);

                entity.Property(e => e.MvCompanyAsset).HasMaxLength(50);

                entity.Property(e => e.MvOrganizationType)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.MvTypeOfEntity).HasMaxLength(50);

                entity.Property(e => e.NotaryName).HasMaxLength(150);

                entity.Property(e => e.OrganizationName)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.TypeOfEntityOther).HasMaxLength(250);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<Participant>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Participant" ) );

                entity.Property(e => e.ParticipantId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CompanyName).HasMaxLength(100);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DateOfBirth).HasColumnType("datetime");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.DocumentNo).HasMaxLength(50);

                entity.Property(e => e.EffectiveWorkingDate).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.IdCardNumber).HasMaxLength(20);

                entity.Property(e => e.MobilePhone).HasMaxLength(20);

                entity.Property(e => e.MothersMaidenName).HasMaxLength(200);

                entity.Property(e => e.MvGender).HasMaxLength(20);

                entity.Property(e => e.MvGrade).HasMaxLength(20);

                entity.Property(e => e.MvIdCardType).HasMaxLength(20);

                entity.Property(e => e.MvMaritalStatus).HasMaxLength(20);

                entity.Property(e => e.MvOccupation).HasMaxLength(20);

                entity.Property(e => e.MvOccupationOther).HasMaxLength(100);

                entity.Property(e => e.MvOccupationStatus).HasMaxLength(20);

                entity.Property(e => e.MvOccupationStatusOther).HasMaxLength(100);

                entity.Property(e => e.MvPlaceOfBirthProvince).HasMaxLength(20);

                entity.Property(e => e.MvPosition).HasMaxLength(20);

                entity.Property(e => e.MvReligion).HasMaxLength(20);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.NameAlias).HasMaxLength(200);

                entity.Property(e => e.ParticipantStatus).HasMaxLength(20);

                entity.Property(e => e.PlaceOfBirth).HasMaxLength(200);

                entity.Property(e => e.Tin).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<ParticipantAddress>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ParticipantAddress" ) );

                entity.Property(e => e.ParticipantAddressId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AddressLine1).HasMaxLength(200);

                entity.Property(e => e.AddressLine2).HasMaxLength(200);

                entity.Property(e => e.AddressLine3).HasMaxLength(200);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.MvAddressType).HasMaxLength(20);

                entity.Property(e => e.MvDistrict).HasMaxLength(20);

                entity.Property(e => e.MvMunicipal).HasMaxLength(20);

                entity.Property(e => e.MvProvince).HasMaxLength(20);

                entity.Property(e => e.MvUrbanVillage).HasMaxLength(20);

                entity.Property(e => e.Phone).HasMaxLength(20);

                entity.Property(e => e.Rt).HasMaxLength(3);

                entity.Property(e => e.Rw).HasMaxLength(3);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.Property(e => e.ZipCode).HasMaxLength(10);
            });

            modelBuilder.Entity<ParticipantBankAccount>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ParticipantBankAccount" ) );

                entity.Property(e => e.ParticipantBankAccountId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.AccountName).HasMaxLength(200);

                entity.Property(e => e.AccountNumber).HasMaxLength(20);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.IsDeleted).HasDefaultValue(false);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<ParticipantBeneficiary>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ParticipantBeneficiary" ) );

                entity.Property(e => e.ParticipantBeneficiaryId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DateOfBirth).HasColumnType("datetime");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.IdNumber).HasMaxLength(20);

                entity.Property(e => e.IsDeleted).HasDefaultValue(false);

                entity.Property(e => e.MvBeneficiaryRelation).HasMaxLength(20);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.PlaceOfBirth).HasMaxLength(200);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<ParticipantChangeRequest>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ParticipantChangeRequest" ) );

                entity.Property(e => e.ParticipantChangeRequestId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DataChange).IsRequired();

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.ParticipantType)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<ParticipantInvestment>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ParticipantInvestment" ) );

                entity.Property(e => e.ParticipantInvestmentId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.InvestmentPurposeOther).HasMaxLength(100);

                entity.Property(e => e.MvGrossIncome).HasMaxLength(20);

                entity.Property(e => e.MvInvestmentPurpose).HasMaxLength(20);

                entity.Property(e => e.MvPremiumPaymentFreq).HasMaxLength(20);

                entity.Property(e => e.MvSourceOfFund).HasMaxLength(20);

                entity.Property(e => e.Premium).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.SourceOfFundOther).HasMaxLength(100);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<ParticipantRiskProfile>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ParticipantRiskProfile" ) );

                entity.Property(e => e.ParticipantRiskProfileId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.ProfileName).HasMaxLength(100);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<ParticipantRiskProfileAnswer>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_ParticipantRiskProfileAnswer" ) );

                entity.Property(e => e.ParticipantRiskProfileAnswerId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.RiskProfileAnwserText).HasMaxLength(500);

                entity.Property(e => e.RiskProfileQuestionText).HasMaxLength(500);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.HasOne(d => d.ParticipantRiskProfile)
                    .WithMany(p => p.ParticipantRiskProfileAnswer)
                    .HasForeignKey(d => d.ParticipantRiskProfileId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("ParticipantRiskProfileAnswer_PK_ParticipantRiskProfile");
            });

            modelBuilder.Entity<Pdpsetting>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_PDPSetting" ) );

                entity.ToTable("PDPSetting");

                entity.Property(e => e.PdpsettingId)
                    .HasColumnName("PDPSettingId")
                    .HasDefaultValueSql("(newid())");

                entity.Property(e => e.CorePdpsettingId).HasColumnName("CorePDPSettingId");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<PdpsettingDetail>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_PDPSettingDetail" ) );

                entity.ToTable("PDPSettingDetail");

                entity.Property(e => e.PdpsettingDetailId)
                    .HasColumnName("PDPSettingDetailId")
                    .HasDefaultValueSql("(newid())");

                entity.Property(e => e.CorePdpsettingDetailId).HasColumnName("CorePDPSettingDetailId");

                entity.Property(e => e.CorePdpsettingId).HasColumnName("CorePDPSettingId");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.FieldName).HasMaxLength(350);

                entity.Property(e => e.PdpsettingId).HasColumnName("PDPSettingId");

                entity.Property(e => e.Type).HasMaxLength(350);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Value).HasMaxLength(50);

                entity.Property(e => e.ValueType).HasMaxLength(50);
            });

            modelBuilder.Entity<PhDpsetting>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_PhDPSetting" ) );

                entity.ToTable("PhDPSetting");

                entity.Property(e => e.PhDpsettingId)
                    .HasColumnName("PhDPSettingId")
                    .HasDefaultValueSql("(newid())");

                entity.Property(e => e.BasicSalary).HasColumnType("decimal(24, 8)");

                entity.Property(e => e.CorePhDpsettingId).HasColumnName("CorePhDPSettingId");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.MvGrade).HasMaxLength(20);

                entity.Property(e => e.MvPosition).HasMaxLength(20);

                entity.Property(e => e.Phdp).HasColumnType("decimal(24, 8)");

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<Pph21ProgressiveRate>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_PPh21ProgressiveRate" ) );

                entity.ToTable("PPh21ProgressiveRate");

                entity.Property(e => e.Pph21ProgressiveRateId)
                    .HasColumnName("PPh21ProgressiveRateId")
                    .HasDefaultValueSql("(newid())");

                entity.Property(e => e.CorePph21ProgressiveRateId).HasColumnName("CorePPh21ProgressiveRateId");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.EndValue).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.StartValue).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.TaxRatePercent).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Product" ) );

                entity.Property(e => e.ProductId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.ContributionType)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.ParticipantType)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<PtkpstatusSetting>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_PTKPStatusSetting" ) );

                entity.ToTable("PTKPStatusSetting");

                entity.Property(e => e.PtkpstatusSettingId)
                    .HasColumnName("PTKPStatusSettingId")
                    .HasDefaultValueSql("(newid())");

                entity.Property(e => e.CorePtkpstatusSettingId).HasColumnName("CorePTKPStatusSettingId");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Description).HasMaxLength(500);

                entity.Property(e => e.Nominal).HasColumnType("decimal(24, 4)");

                entity.Property(e => e.StatusType).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<Repository>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_Repository" ) );

                entity.ToTable("Repository", "general");

                entity.Property(e => e.RepositoryId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.Base64)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Extension)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.FileName)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.MimeType)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Modul)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<RiskProfileAnswer>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_RiskProfileAnswer" ) );

                entity.Property(e => e.RiskProfileAnswerId).ValueGeneratedNever();

                entity.Property(e => e.Answer)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Description).HasMaxLength(2000);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);

                entity.HasOne(d => d.RiskProfileQuestion)
                    .WithMany(p => p.RiskProfileAnswer)
                    .HasForeignKey(d => d.RiskProfileQuestionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("RiskProfileAnswer_FK_RiskProfileQuestion");
            });

            modelBuilder.Entity<RiskProfileQuestion>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_RiskProfileQuestion" ) );

                entity.Property(e => e.RiskProfileQuestionId).ValueGeneratedNever();

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Question)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<RiskProfileScoring>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_RiskProfileScoring" ) );

                entity.Property(e => e.RiskProfileScoringId).ValueGeneratedNever();

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost).HasMaxLength(100);

                entity.Property(e => e.DbUserName).HasMaxLength(100);

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Description).HasMaxLength(2000);

                entity.Property(e => e.ProfileName).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy).HasMaxLength(250);
            });

            modelBuilder.Entity<TaxSetting>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_TaxSetting" ) );

                entity.Property(e => e.TaxSettingId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.PphFinalRate)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("PPhFinalRate");

                entity.Property(e => e.Ptkpfinal)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("PTKPFinal");

                entity.Property(e => e.Status).HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_UserAccount" ) );

                entity.ToTable("UserAccount", "identity");

                entity.Property(e => e.UserAccountId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.TokenExpired).HasColumnType("datetime");

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            modelBuilder.Entity<UserActivity>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_UserActivity" ) );

                entity.ToTable("UserActivity", "log");

                entity.Property(e => e.UserActivityId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.PagePath)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.UserAccount)
                    .WithMany(p => p.UserActivity)
                    .HasForeignKey(d => d.UserAccountId)
                    .HasConstraintName("UserActivity_FK_UserAccount");
            });

            modelBuilder.Entity<UserPassword>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_UserPassword" ) );

                entity.ToTable("UserPassword", "log");

                entity.Property(e => e.UserPasswordId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.PasswordHash).IsRequired();

                entity.HasOne(d => d.UserAccount)
                    .WithMany(p => p.UserPassword)
                    .HasForeignKey(d => d.UserAccountId)
                    .HasConstraintName("UserPassword_FK_UserAccount");
            });

            modelBuilder.Entity<UserRegistration>(entity =>
            {
                entity.ToTable(e => e.HasTrigger ( "Trig_UserRegistration" ) );

                entity.ToTable("UserRegistration", "identity");

                entity.Property(e => e.UserRegistrationId).HasDefaultValueSql("(newid())");

                entity.Property(e => e.CompanyName)
                    .HasMaxLength(150)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbLastUpdate).HasColumnType("datetime");

                entity.Property(e => e.DbUserHost)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.DbUserName)
                    .HasMaxLength(100)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.Dbts)
                    .IsRequired()
                    .IsRowVersion()
                    .IsConcurrencyToken();

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.FullName)
                    .HasMaxLength(200)
                    .UseCollation("Latin1_General_CI_AS");

                entity.Property(e => e.ParticipantType)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.PhoneNumber).HasMaxLength(20);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .UseCollation("Latin1_General_CI_AS");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    #region ConfigureConventions
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
    }
    #endregion
}
