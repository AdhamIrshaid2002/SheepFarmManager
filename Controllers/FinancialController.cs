
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;

namespace sheep.Controllers
{
    [Authorize]
    public class FinancialController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FinancialController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            DateTime? fromDate,
            DateTime? toDate)
        {
            var from = (fromDate ?? DateTime.Today.AddDays(-29)).Date;
            var to = (toDate ?? DateTime.Today).Date;

            if (to < from)
            {
                ModelState.AddModelError("", "تاريخ النهاية يجب أن يكون بعد تاريخ البداية.");
                to = from;
            }

            var endExclusive = to.AddDays(1);

            var salesQuery = _context.Sales.AsQueryable();
            var expensesQuery = _context.FarmExpenses.AsQueryable();

            // الموظف يشاهد بيانات بركسه فقط
            if (!User.IsInRole("Admin"))
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

                if (user == null || user.BarnId == null)
                    return Forbid();

                int barnId = user.BarnId.Value;

                salesQuery = salesQuery.Where(s => s.BarnId == barnId);
                expensesQuery = expensesQuery.Where(e =>
                    e.BarnId == barnId || e.BarnId == null);
            }

            var sales = await salesQuery
                .Where(s => s.CreatedAt >= from &&
                            s.CreatedAt < endExclusive)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            var expenses = await expensesQuery
                .Where(e => e.ExpenseDate >= from &&
                            e.ExpenseDate < endExclusive)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

            var model = new FinancialViewModel
            {
                FromDate = from,
                ToDate = to,
                TotalSales = sales.Sum(s => s.TotalAmount),
                TotalExpenses = expenses.Sum(e => e.Amount),

                // هذه الأرقام مبنية على إجمالي الفواتير
                // وليست على المبالغ المقبوضة والمدفوعة فقط.
                TotalReceived = expenses.Sum(e => e.PaidAmount),
                TotalPaid = expenses.Sum(e => e.PaidAmount)
            };

            foreach (var sale in sales)
            {
                model.Transactions.Add(new FinancialTransactionViewModel
                {
                    Date = sale.CreatedAt,
                    Type = "مبيعة",
                    Description = "فاتورة بيع رقم " + sale.InvoiceNumber +
                        (string.IsNullOrWhiteSpace(sale.CustomerName)
                            ? ""
                            : " - " + sale.CustomerName),
                    Amount = sale.TotalAmount,
                    Status = "بيع"
                });
            }

            foreach (var expense in expenses)
            {
                model.Transactions.Add(new FinancialTransactionViewModel
                {
                    Date = expense.ExpenseDate,
                    Type = "مصروف",
                    Description = expense.Title +
                        (string.IsNullOrWhiteSpace(expense.Supplier)
                            ? ""
                            : " - " + expense.Supplier),
                    Amount = -expense.Amount,
                    Status = expense.PaymentStatus
                });
            }

            model.Transactions = model.Transactions
                .OrderByDescending(t => t.Date)
                .ToList();

            ViewBag.FromDate = from.ToString("yyyy-MM-dd");
            ViewBag.ToDate = to.ToString("yyyy-MM-dd");

            return View(model);
        }
    }
}
