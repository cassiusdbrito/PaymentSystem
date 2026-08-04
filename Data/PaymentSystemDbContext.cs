using Microsoft.EntityFrameworkCore;
using PaymentSystem.Data.Entites;

namespace PaymentSystem.Data
{
    public partial class PaymentSystemDbContext : DbContext
    {
        public PaymentSystemDbContext(DbContextOptions<PaymentSystemDbContext> options) : base(options)
        {
        }

        public virtual DbSet<Payment> Payments { get; set; }

        public virtual DbSet<PaymentRequest> PaymentRequests { get; set; }

        public virtual DbSet<PaymentProcess> PaymentProcesses { get; set; }

        public virtual DbSet<PaymentValidation> PaymentValidations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PaymentSystemDbContext).Assembly);

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Payment>(e =>
            {
                e.HasKey("Id");
            });

            modelBuilder.Entity<PaymentRequest>(e =>
            {
                e.HasKey("Id");
                e.HasOne(e => e.Payment)
                .WithOne()
                .HasForeignKey<PaymentRequest>(e => e.PaymentId);
            });

            modelBuilder.Entity<PaymentProcess>(e =>
            {
                e.HasKey("Id");
                e.HasOne(e => e.Payment)
                .WithOne()
                .HasForeignKey<PaymentProcess>(e => e.PaymentId);
            });

            modelBuilder.Entity<PaymentValidation>(e =>
            {
                e.HasKey("Id");
                e.HasOne(e => e.Payment)
                .WithOne()
                .HasForeignKey<PaymentValidation>(e => e.PaymentId);
            });
                
        }
    }
}
