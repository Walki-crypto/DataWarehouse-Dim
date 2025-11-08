using Microsoft.EntityFrameworkCore;

namespace ETLWorkerService.Models;

public class SalesDataContext : DbContext
{
    private readonly string _connectionString;

    public SalesDataContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<SalesFact> FactSales { get; set; }
    public DbSet<Product> DimProduct { get; set; }
    public DbSet<Customer> DimCustomer { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar FactSales
        modelBuilder.Entity<SalesFact>(entity =>
        {
            entity.ToTable("FactSales");
            entity.HasKey(e => e.SalesKey);
            entity.Property(e => e.SalesKey).HasColumnName("SalesKey");
            entity.Property(e => e.SalesID).HasColumnName("SalesID");
            entity.Property(e => e.LineNumber).HasColumnName("LineNumber");
            entity.Property(e => e.DateKey).HasColumnName("DateKey");
            entity.Property(e => e.ProductKey).HasColumnName("ProductKey");
            entity.Property(e => e.CustomerKey).HasColumnName("CustomerKey");
            entity.Property(e => e.StoreKey).HasColumnName("StoreKey");
            entity.Property(e => e.SalespersonKey).HasColumnName("SalespersonKey");
            entity.Property(e => e.ChannelKey).HasColumnName("ChannelKey");
            entity.Property(e => e.Quantity).HasColumnName("Quantity").HasColumnType("decimal(18,4)");
            entity.Property(e => e.UnitPrice).HasColumnName("UnitPrice").HasColumnType("decimal(18,4)");
            entity.Property(e => e.DiscountAmount).HasColumnName("DiscountAmount").HasColumnType("decimal(18,4)");
            entity.Property(e => e.TotalAmount).HasColumnName("TotalAmount").HasColumnType("decimal(18,4)");
            entity.Property(e => e.CostAmount).HasColumnName("CostAmount").HasColumnType("decimal(18,4)");
            entity.Property(e => e.ProfitAmount).HasColumnName("ProfitAmount").HasColumnType("decimal(18,4)");
            entity.Property(e => e.Currency).HasColumnName("Currency");
            entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");
            entity.Property(e => e.UpdatedAt).HasColumnName("UpdatedAt");
        });

        // Configurar DimProduct
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("DimProduct");
            entity.HasKey(e => e.ProductKey);
        });

        // Configurar DimCustomer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("DimCustomer");
            entity.HasKey(e => e.CustomerKey);
        });
    }
}

