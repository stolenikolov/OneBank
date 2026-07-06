namespace BankApplication.Models;

public class Transaction
{
    public int TransactionId { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public char Type { get; set; }
    public int BankAccountId { get; set; }
}