using System;
using InventorySales.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace InventorySales.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options ) : base(options) {}
    public DbSet<Product> Products {get; set;}
    public DbSet<User> Users {get; set;}


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
    entity.HasIndex(e => e.Username).IsUnique();  // Username unique
    entity.Property(e => e.PasswordHash).IsRequired();
    entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
});

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
             entity.Property(e => e.PurchasePrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SalePrice).HasColumnType("decimal(18,2)");
    
        });
        modelBuilder.Entity<SalesInvoice>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(50);
    entity.HasIndex(e => e.InvoiceNumber).IsUnique();
    entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(200);
    entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
    entity.Property(e => e.PaymentType).IsRequired().HasMaxLength(20);

    entity.HasMany(e => e.Items)
          .WithOne(i => i.SalesInvoice)
          .HasForeignKey(i => i.SalesInvoiceId)
          .OnDelete(DeleteBehavior.Cascade);
});

modelBuilder.Entity<SalesInvoiceItem>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
    entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
    entity.Property(e => e.LineTotal).HasColumnType("decimal(18,2)");

    entity.HasOne(i => i.Product)
          .WithMany()
          .HasForeignKey(i => i.ProductId)
          .OnDelete(DeleteBehavior.Restrict);
});
    }
    public DbSet<SalesInvoice> SalesInvoices { get; set; }
public DbSet<SalesInvoiceItem> SalesInvoiceItems { get; set; }
}
