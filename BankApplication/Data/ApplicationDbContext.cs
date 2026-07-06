using BankApplication.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BankApplication.Models;
namespace BankApplication.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<BankAccount> BankAccounts {get; set;}
    public DbSet<Loan> Loans {get; set;}
    public  DbSet<Transaction> Transactions {get; set;}
    public  DbSet<Card> Cards { get; set; }
    public DbSet<User> BankUsers {get; set;}
    public  DbSet<Employee> Employees {get; set;}
}