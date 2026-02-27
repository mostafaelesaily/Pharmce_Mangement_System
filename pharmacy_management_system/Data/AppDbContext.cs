using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using pharmacy_management_system.Data.Models;

namespace pharmacy_management_system.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<AppUser> appUsers { get; set; }

        public DbSet<Category> categories { get; set; }

        public DbSet<Drugs> Drugs { get; set; }

        public DbSet<Sale> sales { get; set; }

        public DbSet<SaleItem> saleItems { get; set; }

        public DbSet<Log> logs { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Start category Configuration  
            builder.Entity<Category>().HasKey(x => x.id);
            builder.Entity<Category>().Property(x => x.name)
                .IsRequired().HasMaxLength(200);
            builder.Entity<Category>().HasIndex(x => x.name);
            // End Category Configuration .

            // Start Drugs Configuration 
            builder.Entity<Drugs>().HasKey(x => x.id);
            builder.Entity<Drugs>().Property(x => x.name).IsRequired()
                .HasMaxLength(300);

            builder.Entity<Drugs>().Property(x => x.description)
                .HasMaxLength(1000);

            builder.Entity<Drugs>().Property(x => x.price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Entity<Drugs>().Property(x => x.Stock)
                .IsRequired();

            builder.Entity<Drugs>().Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            builder.Entity<Drugs>().Property(x => x.ExpireDate)
                .IsRequired();

            builder.Entity<Drugs>().Property(x => x.ImagePath)
                .HasMaxLength(500);
            builder.Entity<Drugs>().HasIndex(x => x.name);

            // End Drugs Configuration 

            // Start Sale Configuration 

            builder.Entity<Sale>().HasKey(s => s.Id);
            builder.Entity<Sale>().Property(s => s.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Entity<Sale>().Property(s => s.TotalAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Entity<Sale>().Property(s => s.Status)
                .IsRequired()
                .HasDefaultValue(SaleStatus.Pending);
            builder.Entity<Sale>().HasIndex(x => x.TotalAmount);
            // End Sale Configuration       

            // Start SaleItem Configuration
            builder.Entity<SaleItem>().HasKey(si => si.Id);
            builder.Entity<SaleItem>().Property(si => si.saleId)
                .IsRequired();

            builder.Entity<SaleItem>().Property(si => si.DrugId)
                .IsRequired();

            builder.Entity<SaleItem>().Property(si => si.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Entity<SaleItem>().Property(si => si.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            builder.Entity<SaleItem>().HasIndex(x => x.saleId);
            // End SaleItem Configuration

            // Start Log Configuration
            builder.Entity<Log>().HasKey(l => l.id);
            builder.Entity<Log>().Property(l => l.userId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Entity<Log>().Property(l => l.Action)
                .IsRequired()
                .HasMaxLength(200);

            builder.Entity<Log>().Property(l => l.Detailes)
                .HasMaxLength(1000);

            builder.Entity<Log>().Property(l => l.DateTime)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();
            builder.Entity<Log>().HasIndex(x => x.Action);
            // End Log Configuration

            // Relations Start
            // Drugs-Category Relation Start
            builder.Entity<Drugs>()
                .HasOne(d => d.category)
                .WithMany(d => d.Drugs)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            // Drugs-Category Relation Start
            // Sale-User Relation Start 
            builder.Entity<Sale>()
                .HasOne(s => s.User)
                .WithMany(u => u.Sales)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            // Sale-User Relation End.

            // SaleItem-Sales Relations Start
            builder.Entity<SaleItem>()
                .HasOne(si => si.Sales)
                .WithMany(s => s.SaleItems)
                .HasForeignKey(si => si.saleId)
                .OnDelete(DeleteBehavior.Restrict);
            // SaleItem-Sales Relations End.

            // SaleItem-Drugs Relation Start

            builder.Entity<SaleItem>()
                .HasOne(si => si.Drugs)
                .WithMany(d => d.saleItems)
                .HasForeignKey(si => si.DrugId)
                .OnDelete(DeleteBehavior.Restrict);
            // SaleItem-Drugs Relation End.
            // Log - AppUser Relation Start
            builder.Entity<Log>()
                .HasOne(l => l.appUser)
                .WithMany(u => u.Logs)
                .HasForeignKey(l => l.userId)
                .OnDelete(DeleteBehavior.Restrict);
            // Log - AppUser Relation End

            // Relations End.
        }

    }
}
