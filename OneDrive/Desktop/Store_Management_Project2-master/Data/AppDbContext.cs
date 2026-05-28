using Microsoft.EntityFrameworkCore;
using Store_Management_Project2.Model;

namespace Store_Management_Project2.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = "server=localhost;port=3306;database=store_db;user=root;password=123456789;";
                optionsBuilder.UseMySql(connectionString);
            }
        }
    }
}