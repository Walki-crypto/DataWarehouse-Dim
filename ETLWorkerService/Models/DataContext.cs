using Microsoft.EntityFrameworkCore;

namespace ETLWorkerService.Models;

public class DataContext : DbContext
{
    private readonly string _connectionString;

    public DataContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<DataModel> DataModels { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }
}

