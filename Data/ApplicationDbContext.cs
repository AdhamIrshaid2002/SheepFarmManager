
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using sheep.Models;

namespace sheep.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Sheep> Sheep { get; set; } = null!;
        public DbSet<Barn> Barns { get; set; } = null!;
        public DbSet<SheepVaccination> SheepVaccinations { get; set; } = null!;
        public DbSet<FarmExpense> FarmExpenses { get; set; } = null!;

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Sale> Sales { get; set; } = null!;
        public DbSet<SaleItem> SaleItems { get; set; } = null!;
        public DbSet<SalePayment> SalePayments { get; set; } = null!;
        public DbSet<ExpensePayment> ExpensePayments { get; set; } = null!;
        public DbSet<StockMovement> StockMovements { get; set; } = null!;
        public DbSet<BirthRecord> BirthRecords { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // الموظف والبركس: موظف واحد لكل بركس
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Barn)
                .WithOne(b => b.Employee)
                .HasForeignKey<ApplicationUser>(u => u.BarnId)
                .OnDelete(DeleteBehavior.Restrict);

            // الأغنام والبركس
            builder.Entity<Sheep>()
                .HasOne(s => s.Barn)
                .WithMany(b => b.Sheep)
                .HasForeignKey(s => s.BarnId)
                .OnDelete(DeleteBehavior.Restrict);

            // منع تكرار رقم الخروف داخل البركس
            builder.Entity<Sheep>()
                .HasIndex(s => new { s.BarnId, s.TagNumber })
                .IsUnique()
                .HasFilter("[BarnId] IS NOT NULL");

            // التطعيمات والأغنام
            builder.Entity<SheepVaccination>()
                .HasOne(v => v.Sheep)
                .WithMany()
                .HasForeignKey(v => v.SheepId)
                .OnDelete(DeleteBehavior.Restrict);

            // المصاريف والبركس
            builder.Entity<FarmExpense>()
                .HasOne(e => e.Barn)
                .WithMany()
                .HasForeignKey(e => e.BarnId)
                .OnDelete(DeleteBehavior.Restrict);

            // المنتجات والبركس
            builder.Entity<Product>()
                .HasOne(p => p.Barn)
                .WithMany()
                .HasForeignKey(p => p.BarnId)
                .OnDelete(DeleteBehavior.Restrict);

            // منع تكرار رقم فاتورة البيع داخل البركس
            builder.Entity<Sale>()
                .HasIndex(s => new { s.BarnId, s.InvoiceNumber })
                .IsUnique();

            // فواتير البيع والبركس
            builder.Entity<Sale>()
                .HasOne(s => s.Barn)
                .WithMany()
                .HasForeignKey(s => s.BarnId)
                .OnDelete(DeleteBehavior.Restrict);

            // تفاصيل الفاتورة
            builder.Entity<SaleItem>()
                .HasOne(i => i.Sale)
                .WithMany(s => s.Items)
                .HasForeignKey(i => i.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            // الخروف المباع
            builder.Entity<SaleItem>()
                .HasOne(i => i.Sheep)
                .WithMany()
                .HasForeignKey(i => i.SheepId)
                .OnDelete(DeleteBehavior.Restrict);

            // المنتج المباع
            builder.Entity<SaleItem>()
                .HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // منع تسجيل الخروف نفسه في أكثر من عملية بيع
            builder.Entity<SaleItem>()
                .HasIndex(i => i.SheepId)
                .IsUnique()
                .HasFilter("[SheepId] IS NOT NULL");

            // دفعات فواتير البيع
            builder.Entity<SalePayment>()
                .HasOne(p => p.Sale)
                .WithMany()
                .HasForeignKey(p => p.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            // دفعات المصاريف
            builder.Entity<ExpensePayment>()
                .HasOne(p => p.FarmExpense)
                .WithMany()
                .HasForeignKey(p => p.FarmExpenseId)
                .OnDelete(DeleteBehavior.Restrict);

            // حركات المخزون والمنتجات
            builder.Entity<StockMovement>()
                .HasOne(m => m.Product)
                .WithMany()
                .HasForeignKey(m => m.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // حركات المخزون والبركس
            builder.Entity<StockMovement>()
                .HasOne(m => m.Barn)
                .WithMany()
                .HasForeignKey(m => m.BarnId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
