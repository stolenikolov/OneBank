using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BankApplication.Data;
using BankApplication.Models;
using Microsoft.AspNetCore.Authorization;

namespace BankApplication.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var identityUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var currentUser = await _context.BankUsers
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (currentUser == null) return View(new List<BankAccount>());

            var bankAccounts = await _context.BankAccounts
                .Include(b => b.Transactions)
                .Include(b => b.Cards)
                .Where(b => b.UserId == currentUser.Id)
                .ToListAsync();

            return View(bankAccounts);
        }

        [HttpPost]
        public async Task<IActionResult> Deposit(int id, decimal amount)
        {
            var bankAccount = await _context.BankAccounts.FindAsync(id);
            if (bankAccount == null) return NotFound();
            if (amount <= 0) return RedirectToAction(nameof(Index));

            bankAccount.Balance += amount;

            _context.Transactions.Add(new Transaction
            {
                SenderId = bankAccount.UserId,
                ReceiverId = bankAccount.UserId,
                Amount = amount,
                CreatedAt = DateTime.Now,
                Type = '+',
                BankAccountId = bankAccount.Id
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Withdraw(int id, decimal amount)
        {
            var bankAccount = await _context.BankAccounts.FindAsync(id);
            if (bankAccount == null) return NotFound();
            if (amount <= 0 || bankAccount.Balance < amount) return RedirectToAction(nameof(Index));

            bankAccount.Balance -= amount;

            _context.Transactions.Add(new Transaction
            {
                SenderId = bankAccount.UserId,
                ReceiverId = bankAccount.UserId,
                Amount = amount,
                CreatedAt = DateTime.Now,
                Type = '-',
                BankAccountId = bankAccount.Id
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Transfer(int id, string receiverAccount, decimal amount)
        {
            var senderAccount = await _context.BankAccounts.FindAsync(id);
            if (senderAccount == null) return NotFound();

            var receiverBankAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.AccountNumber == receiverAccount);

            if (receiverBankAccount == null || amount <= 0 || senderAccount.Balance < amount)
                return RedirectToAction(nameof(Index));

            senderAccount.Balance -= amount;
            receiverBankAccount.Balance += amount;

            _context.Transactions.Add(new Transaction
            {
                SenderId = senderAccount.UserId,
                ReceiverId = receiverBankAccount.UserId,
                Amount = amount,
                CreatedAt = DateTime.Now,
                Type = '-',
                BankAccountId = senderAccount.Id
            });

            _context.Transactions.Add(new Transaction
            {
                SenderId = senderAccount.UserId,
                ReceiverId = receiverBankAccount.UserId,
                Amount = amount,
                CreatedAt = DateTime.Now,
                Type = '+',
                BankAccountId = receiverBankAccount.Id
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Loan(int id)
        {
            var bankAccount = await _context.BankAccounts.FindAsync(id);
            if (bankAccount == null) return NotFound();
            return View(bankAccount);
        }

        [HttpPost]
        public async Task<IActionResult> Loan(int id, decimal amount, decimal interestRate, int months)
        {
            var bankAccount = await _context.BankAccounts.FindAsync(id);
            if (bankAccount == null) return NotFound();

            _context.Loans.Add(new Loan
            {
                UserId = bankAccount.UserId,
                Amount = amount,
                InterestRate = interestRate,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(months),
                IsApproved = false,
                RemainingAmount = amount + (amount * interestRate / 100)
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var bankAccount = await _context.BankAccounts
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bankAccount == null) return NotFound();
            return View(bankAccount);
        }

        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.BankUsers, "Id", "FirstName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UserId,Balance,AccountNumber,CreatedAt")] BankAccount bankAccount)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bankAccount);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.BankUsers, "Id", "FirstName", bankAccount.UserId);
            return View(bankAccount);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var bankAccount = await _context.BankAccounts.FindAsync(id);
            if (bankAccount == null) return NotFound();
            ViewData["UserId"] = new SelectList(_context.BankUsers, "Id", "FirstName", bankAccount.UserId);
            return View(bankAccount);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,Balance,AccountNumber,CreatedAt")] BankAccount bankAccount)
        {
            if (id != bankAccount.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bankAccount);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BankAccountExists(bankAccount.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.BankUsers, "Id", "FirstName", bankAccount.UserId);
            return View(bankAccount);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var bankAccount = await _context.BankAccounts
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bankAccount == null) return NotFound();
            return View(bankAccount);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bankAccount = await _context.BankAccounts.FindAsync(id);
            if (bankAccount != null) _context.BankAccounts.Remove(bankAccount);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BankAccountExists(int id)
        {
            return _context.BankAccounts.Any(e => e.Id == id);
        }
    }
}