using DigitalWalletDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalWalletDAL.Configurations;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).ValueGeneratedNever();
        builder.Property(w => w.UserId).IsRequired();
        builder.Property(w => w.CreatedAtUtc);

        builder.ComplexProperty(w => w.Balance, money =>
        {
            money.Property(m => m.Amount).HasColumnName("BalanceAmount").HasPrecision(18, 2);
            money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
        });

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // PostgreSQL xmin as the concurrency token
        builder.Property<uint>("Version").IsRowVersion();

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Wallets_Balance", "\"BalanceAmount\" >= 0"));
    }
}
