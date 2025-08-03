using Microsoft.EntityFrameworkCore;
using PayHub.Domain.Entities;

namespace PayHub.Infrastructure.Data;

public class PayHubDbContext : DbContext
{
    public PayHubDbContext(DbContextOptions<PayHubDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);
            
            entity.Property(e => e.DocumentId)
                .IsRequired()
                .HasMaxLength(20);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(e => e.CreatedAt)
                .IsRequired();
            
            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.HasIndex(e => e.Email)
                .IsUnique();
                
            entity.HasIndex(e => e.DocumentId)
                .IsUnique();

            entity.ToTable("Users");
        });

        // Configuración de Wallet
        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            
            entity.Property(e => e.UserId)
                .IsRequired();
            
            entity.Property(e => e.Balance)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.CreatedAt)
                .IsRequired();
            
            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            // Índice para optimizar consultas por usuario
            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_Wallets_UserId");

            entity.HasOne(e => e.User)
                .WithMany(u => u.Wallets)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.ToTable("Wallets");
        });

        // Configuración de Transaction
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            
            entity.Property(e => e.WalletId)
                .IsRequired();
            
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            
            entity.Property(e => e.Type)
                .IsRequired()
                .HasConversion<int>();
            
            entity.Property(e => e.CreatedAt)
                .IsRequired();

            // Índices para optimizar consultas
            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_Transactions_CreatedAt");
                
            entity.HasIndex(e => new { e.WalletId, e.CreatedAt })
                .HasDatabaseName("IX_Transactions_WalletId_CreatedAt");

            entity.HasOne(e => e.Wallet)
                .WithMany(w => w.Transactions)
                .HasForeignKey(e => e.WalletId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.ToTable("Transactions");
        });
    }
}