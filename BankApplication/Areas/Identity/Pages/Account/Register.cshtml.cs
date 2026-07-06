using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BankApplication.Models;
using BankApplication.Data;

namespace BankApplication.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public RegisterModel(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; }

    public class InputModel
    {
        [Required] public string FirstName { get; set; }
        [Required] public string LastName { get; set; }
        [Required][EmailAddress] public string Email { get; set; }
        [Required][DataType(DataType.Password)] public string Password { get; set; }
        [Required][DataType(DataType.Password)][Compare("Password")] public string ConfirmPassword { get; set; }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            var user = new IdentityUser { UserName = Input.Email, Email = Input.Email };
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                var newUser = new User
                {
                    FirstName = Input.FirstName,
                    LastName = Input.LastName,
                    IdentityUserId = user.Id
                };
                _context.BankUsers.Add(newUser);
                await _context.SaveChangesAsync();
                var bankAccount = new BankAccount
                {
                    UserId = newUser.Id,
                    Balance = 0,
                    AccountNumber = Guid.NewGuid().ToString().Substring(0, 10).ToUpper(),
                    CreatedAt = DateTime.Now
                };
                _context.BankAccounts.Add(bankAccount);
                await _context.SaveChangesAsync();
                var card = new Card
                {
                    CardNumber = GenerateCardNumber(),
                    ExpiryDate = DateTime.Now.AddYears(4),
                    CVV = new Random().Next(100, 999).ToString(),
                    IsActive = true,
                    BankAccountId = bankAccount.Id
                };
                _context.Cards.Add(card);
                await _context.SaveChangesAsync();

                await _signInManager.SignInAsync(user, isPersistent: false);
                return Redirect("/Dashboard");
            }
            
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        return Page();
    }
    private string GenerateCardNumber()
    {
        var random = new Random();
        return string.Join("-", Enumerable.Range(0, 4)
            .Select(_ => random.Next(1000, 9999).ToString()));
    }
}