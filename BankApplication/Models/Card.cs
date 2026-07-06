namespace BankApplication.Models;

public class Card
{
    public int CardId {get; set;}
    public string CardNumber {get; set;}
    public DateTime ExpiryDate {get; set;}
    public string CVV {get; set;}
    public bool IsActive {get; set;}
    public int BankAccountId {get; set;}
}