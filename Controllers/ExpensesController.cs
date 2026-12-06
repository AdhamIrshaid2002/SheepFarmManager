
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;

namespace sheep.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class ExpensesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ExpensesController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // التحقق مما إذا كان المستخدم مديرًا
        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        // الحصول على رقم بركس الموظف الحالي
        private async Task<int?> GetEmployeeBarnIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.BarnId;
        }

        // تحميل قائمة البركسات للمدير
        private async Task LoadBarnsAsync()
        {
            var barns = await _context.Barns
                .AsNoTracking()
                .OrderBy(b => b.Name)
                .ToListAsync();

            ViewBag.Barns = new SelectList(
                barns,
                "Id",
                "Name");
        }

        // جلب الفواتير التي يستطيع المستخدم الوصول إليها
        private async Task<IQueryable<FarmExpense>>
            GetAccessibleExpensesAsync()
        {
            if (IsAdmin())
            {
                return _context.FarmExpenses;
            }

            var barnId = await GetEmployeeBarnIdAsync();

            if (barnId == null)
            {
                return _context.FarmExpenses.Where(e => false);
            }

            return _context.FarmExpenses
                .Where(e => e.BarnId == barnId);
        }

        // عرض الفواتير
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IQueryable<FarmExpense> query;

            if (IsAdmin())
            {
                query = _context.FarmExpenses;
            }
            else
            {
                var barnId = await GetEmployeeBarnIdAsync();

                if (barnId == null)
                {
                    return Forbid();
                }

                query = _context.FarmExpenses
                    .Where(e => e.BarnId == barnId);
            }

            var expenses = await query
                .Include(e => e.Barn)
                .AsNoTracking()
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

            return View(expenses);
        }

        // فتح صفحة إضافة فاتورة
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (IsAdmin())
            {
                await LoadBarnsAsync();
            }
            else
            {
                var barnId = await GetEmployeeBarnIdAsync();

                if (barnId == null)
                {
                    return Forbid();
                }
            }

            var expense = new FarmExpense
            {
                ExpenseDate = DateTime.Today
            };

            return View(expense);
        }

        // حفظ الفاتورة الجديدة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FarmExpense expense)
        {
            if (IsAdmin())
            {
                if (expense.BarnId.HasValue)
                {
                    bool barnExists = await _context.Barns
                        .AnyAsync(b => b.Id == expense.BarnId.Value);

                    if (!barnExists)
                    {
                        ModelState.AddModelError(
                            nameof(expense.BarnId),
                            "البركس المحدد غير موجود.");
                    }
                }
            }
            else
            {
                var barnId = await GetEmployeeBarnIdAsync();

                if (barnId == null)
                {
                    return Forbid();
                }

                // تجاهل أي BarnId يرسله الموظف وربط الفاتورة ببركسه
                expense.BarnId = barnId;
            }

            ValidatePayment(expense);

            if (!ModelState.IsValid)
            {
                if (IsAdmin())
                {
                    await LoadBarnsAsync();
                }

                return View(expense);
            }

            _context.FarmExpenses.Add(expense);

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تسجيل الفاتورة بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // فتح صفحة تعديل فاتورة
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var query = await GetAccessibleExpensesAsync();

            var expense = await query
                .Include(e => e.Barn)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        // حفظ تعديلات الفاتورة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            FarmExpense expense)
        {
            if (id != expense.Id)
            {
                return BadRequest();
            }

            var query = await GetAccessibleExpensesAsync();

            var existingExpense = await query
                .Include(e => e.Barn)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (existingExpense == null)
            {
                return NotFound();
            }

            // المحافظة على البركس الأصلي وعدم تغييره من النموذج
            expense.BarnId = existingExpense.BarnId;

            ValidatePayment(expense);

            if (!ModelState.IsValid)
            {
                // إبقاء البيانات التي أدخلها المستخدم عند وجود خطأ
                expense.Barn = existingExpense.Barn;

                return View(expense);
            }

            // تحديث الحقول المسموح بتعديلها فقط
            existingExpense.Category = expense.Category;
            existingExpense.Title = expense.Title;
            existingExpense.Supplier = expense.Supplier;
            existingExpense.InvoiceNumber = expense.InvoiceNumber;
            existingExpense.Amount = expense.Amount;
            existingExpense.PaidAmount = expense.PaidAmount;
            existingExpense.ExpenseDate = expense.ExpenseDate;
            existingExpense.DueDate = expense.DueDate;
            existingExpense.Notes = expense.Notes;

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تعديل الفاتورة بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // فتح صفحة تأكيد الحذف
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var query = await GetAccessibleExpensesAsync();

            var expense = await query
                .Include(e => e.Barn)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        // تنفيذ الحذف
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var query = await GetAccessibleExpensesAsync();

            var expense = await query
                .FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null)
            {
                return NotFound();
            }

            _context.FarmExpenses.Remove(expense);

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم حذف الفاتورة بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // التحقق من صحة المبالغ
        private void ValidatePayment(FarmExpense expense)
        {
            if (expense.PaidAmount > expense.Amount)
            {
                ModelState.AddModelError(
                    nameof(expense.PaidAmount),
                    "المبلغ المدفوع لا يمكن أن يتجاوز قيمة الفاتورة.");
            }

            if (expense.PaidAmount < 0)
            {
                ModelState.AddModelError(
                    nameof(expense.PaidAmount),
                    "المبلغ المدفوع لا يمكن أن يكون سالبًا.");
            }
        }
    }
}
