namespace BankApplication.Models;

public class Loan
{
    public int LoanId {get; set;}
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public decimal InterestRate {get; set;}
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsApproved {get; set;}
    public decimal RemainingAmount {get; set;}
}