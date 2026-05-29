using LOS.Models;
using Microsoft.EntityFrameworkCore;

namespace LOS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<KYCDocument> KYCDocuments { get; set; }
        public DbSet<CibilReport> CibilReports { get; set; }
        public DbSet<EligibilityResult> EligibilityResults { get; set; }
        public DbSet<ScoreCard> ScoreCards { get; set; }
        public DbSet<LoanDeals> LoanDeals { get; set; }
        public DbSet<DealReviews> DealReviews { get; set; }
        public DbSet<SanctionLetter> SanctionLetters { get; set; }
        public DbSet<Disbursement> Disbursements { get; set; }
        public DbSet<LoanType> LoanTypes { get; set; }
        public DbSet<RegistrationOtp> RegistrationOtps { get; set; }
        public DbSet<LoanAccount> LoanAccounts { get; set; }
        public DbSet<EMISchedule> EMISchedules { get; set; }
        public DbSet<LoanPayment> LoanPayments { get; set; }
        public DbSet<InterestAccrual> InterestAccruals { get; set; }
        public DbSet<PenaltyCharge> PenaltyCharges { get; set; }
        public DbSet<ForeclosureRequest> ForeclosureRequests { get; set; }
        public DbSet<LoanClosure> LoanClosures { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<KYCDocument>(k =>
            {
                k.HasOne(x => x.Customer)
                .WithMany(x => x.KYCDocument)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CibilReport>(c =>
            {
                c.HasOne(x => x.Customer)
                .WithOne(x => x.CibilReport)
                .HasForeignKey<CibilReport>(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ScoreCard>(s =>
            {
                s.HasOne(x => x.Customer)
                .WithOne(x => x.ScoreCard)
                .HasForeignKey<ScoreCard>(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<EligibilityResult>(e =>
            {
                e.HasOne(x => x.Customer)
                .WithOne(x => x.EligibilityResult)
                .HasForeignKey<EligibilityResult>(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<LoanDeals>(l =>
            {
                l.HasOne(x => x.Customer)
                .WithMany(x => x.LoanDeals)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

                l.HasOne(x => x.LoanType)
                .WithMany(x => x.LoanDeals)
                .HasForeignKey(x => x.LoanTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<DealReviews>(d =>
            {
                d.HasOne(x => x.LoanDeals)
                .WithOne(x => x.DealReviews)
                .HasForeignKey<DealReviews>(x => x.LoanDealId)
                .OnDelete(DeleteBehavior.Cascade);

                d.HasOne(x => x.Officer)
                .WithMany()
                .HasForeignKey(x => x.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<SanctionLetter>(s =>
            {
                s.HasOne(x => x.LoanDeals)
                .WithOne(x => x.SanctionLetter)
                .HasForeignKey<SanctionLetter>(x => x.LoanDealId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Disbursement>(d =>
            {
                d.HasOne(x => x.LoanDeals)
                .WithOne(x => x.Disbursement)
                .HasForeignKey<Disbursement>(x => x.LoanDealId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<LoanAccount>(l =>
            {
                l.HasOne(x => x.Customer)
                .WithMany(x => x.LoanAccounts)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

                l.HasOne(x => x.LoanDeal)
                .WithOne(x => x.LoanAccount)
                .HasForeignKey<LoanAccount>(x => x.LoanDealId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<EMISchedule>(e =>
            {
                e.HasOne(x => x.LoanAccount)
                .WithMany(x => x.EMISchedules)
                .HasForeignKey(x => x.LoanAccountId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<LoanPayment>(p =>
            {
                p.HasOne(x => x.LoanAccount)
                .WithMany(x => x.LoanPayments)
                .HasForeignKey(x => x.LoanAccountId)
                .OnDelete(DeleteBehavior.Restrict);

                p.HasOne(x => x.EMISchedule)
                .WithMany(x => x.LoanPayments)
                .HasForeignKey(x => x.EMIScheduleId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<InterestAccrual>(i =>
            {
                i.HasOne(x => x.LoanAccount)
                .WithOne(x => x.InterestAccrual)
                .HasForeignKey<InterestAccrual>(x => x.LoanAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<PenaltyCharge>(p =>
            {
                p.HasOne(x => x.LoanAccount)
                .WithMany(x => x.PenaltyCharges)
                .HasForeignKey(x => x.LoanAccountId)
                .OnDelete(DeleteBehavior.Restrict);

                p.HasOne(x => x.EMISchedule)
                .WithMany(x => x.PenaltyCharges)
                .HasForeignKey(x => x.EMIScheduleId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ForeclosureRequest>(f =>
            {
                f.HasOne(x => x.LoanAccount)
                .WithMany(x => x.ForeclosureRequests)
                .HasForeignKey(x => x.LoanAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<LoanClosure>(c =>
            {
                c.HasOne(x => x.LoanAccount)
                .WithOne(x => x.LoanClosure)
                .HasForeignKey<LoanClosure>(x => x.LoanAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Ticket>(t =>
            {
                t.HasOne(x => x.Customer)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}