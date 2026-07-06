using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BankApplication.Models;

public class User
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    public string IdentityUserId { get; set; }
    public int Id { get; set; }
    public List<Card> Cards { get; set; } = new List<Card>();
    public List<Loan> Loans { get; set; } = new List<Loan>();
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();
}