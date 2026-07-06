namespace BankApplication.Models;

public class BankAccount
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public decimal Balance { get; set; }
    public string AccountNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    public List<Card> Cards { get; set; } = new List<Card>();
    public List<Loan> Loans { get; set; }= new List<Loan>();
}