using BankingApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApp.API.Data
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Transfer> Transfers { get; set; }
        public DbSet<Customer> Customers { get; set; } // Assuming Customer is another model in your application
    }
}