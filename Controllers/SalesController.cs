
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;

namespace sheep.Controllers
{
    [Authorize]
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض سجل المبيعات
        public async Task<IActionResult> Index()
        {
            var query = _context.Sales
                .Include(s => s.Barn)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

                if (user?.BarnId == null)
                    return Forbid();

                query = query.Where(s => s.BarnId == user.BarnId.Value);
            }

            var sales = await query
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return View(sales);
        }

        // فتح صفحة تسجيل مبيعة
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadBarnsAsync();
            await LoadSheepListAsync();

            return View(new Sale());
        }

        // حفظ مبيعة جديدة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Sale sale,
            string? itemDescription,
            decimal quantity,
            decimal unitPrice,
            int? sheepId)
        {
            // الموظف يستطيع البيع من بركسه فقط
            if (!User.IsInRole("Admin"))
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

                if (user?.BarnId == null)
                    return Forbid();

                sale.BarnId = user.BarnId.Value;
            }

            // إزالة الحقول التي لا يرسلها النموذج كقيم نهائية
            ModelState.Remove(nameof(sale.Items));
            ModelState.Remove(nameof(sale.Barn));
            ModelState.Remove(nameof(sale.TotalAmount));
            ModelState.Remove(nameof(sale.InvoiceNumber));

            if (string.IsNullOrWhiteSpace(sale.CustomerName))
                ModelState.AddModelError(nameof(sale.CustomerName), "اسم الزبون مطلوب.");

            if (string.IsNullOrWhiteSpace(itemDescription) && sheepId == null)
                ModelState.AddModelError("itemDescription", "وصف المبيعة مطلوب.");

            if (quantity <= 0)
                ModelState.AddModelError("quantity", "الكمية يجب أن تكون أكبر من صفر.");

            if (unitPrice < 0)
                ModelState.AddModelError("unitPrice", "السعر لا يمكن أن يكون سالبًا.");

            // التأكد من وجود البركس
            bool barnExists = await _context.Barns
                .AnyAsync(b => b.Id == sale.BarnId);

            if (!barnExists)
                ModelState.AddModelError(nameof(sale.BarnId), "البركس المحدد غير صحيح.");

            Sheep? selectedSheep = null;

            // إذا كانت المبيعة لخروف مسجل
            if (sheepId.HasValue)
            {
                selectedSheep = await _context.Sheep
                    .FirstOrDefaultAsync(s => s.Id == sheepId.Value);

                if (selectedSheep == null)
                {
                    ModelState.AddModelError("sheepId", "الخروف المحدد غير موجود.");
                }
                else
                {
                    if (selectedSheep.IsSold)
                    {
                        ModelState.AddModelError("sheepId", "هذا الخروف مباع سابقًا.");
                    }

                    if (selectedSheep.BarnId != sale.BarnId)
                    {
                        ModelState.AddModelError(
                            "sheepId",
                            "الخروف لا يتبع البركس المحدد.");
                    }

                    // بيع الخروف يكون وحدة واحدة
                    if (quantity != 1)
                    {
                        ModelState.AddModelError(
                            "quantity",
                            "كمية الخروف يجب أن تكون 1.");
                    }

                    // منع بيع الخروف إذا كان مربوطًا بفاتورة سابقة
                    bool alreadyInSale = await _context.SaleItems
                        .AnyAsync(i => i.SheepId == sheepId.Value);

                    if (alreadyInSale)
                    {
                        ModelState.AddModelError(
                            "sheepId",
                            "هذا الخروف مرتبط بمبيعة سابقة.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadBarnsAsync();
                await LoadSheepListAsync(sale.BarnId);

                return View(sale);
            }

            // تجهيز بيانات الفاتورة
            sale.InvoiceNumber =
                "INV-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");

            sale.CreatedAt = DateTime.Now;

            // إذا كان البيع لخروف، يكون السعر الإجمالي سعر الخروف
            sale.TotalAmount = quantity * unitPrice;

            if (selectedSheep != null)
            {
                sale.Notes = string.IsNullOrWhiteSpace(sale.Notes)
                    ? "بيع الخروف رقم: " + selectedSheep.TagNumber
                    : "بيع الخروف رقم: " + selectedSheep.TagNumber
                      + " - " + sale.Notes;
            }
            else
            {
                sale.Notes = string.IsNullOrWhiteSpace(sale.Notes)
                    ? itemDescription
                    : itemDescription + " - " + sale.Notes;
            }

            // إنشاء بند المبيعة
            var saleItem = new SaleItem
            {
                SheepId = selectedSheep?.Id,
                Quantity = quantity,
                UnitPrice = unitPrice,
                UnitCost = selectedSheep?.PurchasePrice ?? 0
            };

            sale.Items.Add(saleItem);

            // تحديث حالة الخروف عند بيعه
            if (selectedSheep != null)
            {
                selectedSheep.IsSold = true;
                selectedSheep.SaleDate = DateTime.Today;
            }

            // حفظ الفاتورة والخروف في قاعدة البيانات
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Sales.Add(sale);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] = selectedSheep != null
                    ? "تم بيع الخروف وتسجيله في سجل المبيعات بنجاح."
                    : "تمت إضافة المبيعة بنجاح.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "تعذر حفظ المبيعة. تأكد من البيانات وحاول مرة أخرى.";

                await LoadBarnsAsync();
                await LoadSheepListAsync(sale.BarnId);

                return View(sale);
            }
        }

        // فتح صفحة تعديل الفاتورة
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sale = await _context.Sales
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return NotFound();

            if (!await CanAccessBarnAsync(sale.BarnId))
                return Forbid();

            await LoadBarnsAsync();

            return View(sale);
        }

        // حفظ تعديل الفاتورة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            string? customerName,
            string? customerPhone,
            DateTime createdAt,
            string? notes,
            int? barnId)
        {
            var sale = await _context.Sales
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return NotFound();

            if (!await CanAccessBarnAsync(sale.BarnId))
                return Forbid();

            if (string.IsNullOrWhiteSpace(customerName))
                ModelState.AddModelError("customerName", "اسم الزبون مطلوب.");

            if (customerName?.Length > 150)
                ModelState.AddModelError("customerName", "اسم الزبون طويل جدًا.");

            if (customerPhone?.Length > 30)
                ModelState.AddModelError("customerPhone", "رقم الهاتف طويل جدًا.");

            if (notes?.Length > 500)
                ModelState.AddModelError("notes", "الملاحظات طويلة جدًا.");

            if (User.IsInRole("Admin"))
            {
                if (barnId == null ||
                    !await _context.Barns.AnyAsync(b => b.Id == barnId.Value))
                {
                    ModelState.AddModelError("barnId", "اختر بركسًا صحيحًا.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadBarnsAsync();
                return View(sale);
            }

            sale.CustomerName = customerName;
            sale.CustomerPhone = customerPhone;
            sale.CreatedAt = createdAt;
            sale.Notes = notes;

            if (User.IsInRole("Admin"))
                sale.BarnId = barnId!.Value;

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تعديل الفاتورة بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // حذف الفاتورة
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return NotFound();

            if (!await CanAccessBarnAsync(sale.BarnId))
                return Forbid();

            bool hasPayments = await _context.SalePayments
                .AnyAsync(p => p.SaleId == id);

            if (hasPayments)
            {
                TempData["Error"] =
                    "لا يمكن حذف الفاتورة لوجود دفعات مرتبطة بها.";

                return RedirectToAction(nameof(Index));
            }

            // لا نحذف الفاتورة تلقائيًا إذا كانت تحتوي خروفًا مباعًا؛
            // حتى لا نفقد سجل البيع أو نغيّر حالته دون مراجعة.
            if (sale.Items.Any(i => i.SheepId.HasValue))
            {
                TempData["Error"] =
                    "الفاتورة مرتبطة بخروف مباع. لا يمكن حذفها قبل معالجة سجل البيع.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.SaleItems.RemoveRange(sale.Items);
                _context.Sales.Remove(sale);

                await _context.SaveChangesAsync();

                TempData["Success"] = "تم حذف الفاتورة بنجاح.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "تعذر حذف الفاتورة لأنها مرتبطة بسجلات أخرى.";
            }

            return RedirectToAction(nameof(Index));
        }

        // التحقق من صلاحية الوصول إلى البركس
        private async Task<bool> CanAccessBarnAsync(int barnId)
        {
            if (User.IsInRole("Admin"))
                return true;

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

            return user?.BarnId == barnId;
        }

        // تحميل قائمة البركسات
        private async Task LoadBarnsAsync()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.Barns = new SelectList(
                    await _context.Barns.ToListAsync(),
                    "Id",
                    "Name");
            }
            else
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

                ViewBag.BarnId = user?.BarnId;
            }
        }

        // تحميل الخراف غير المباعة
        private async Task LoadSheepListAsync(int? barnId = null)
        {
            var query = _context.Sheep
                .Where(s => !s.IsSold)
                .AsQueryable();

            if (User.IsInRole("Admin"))
            {
                // المدير يرى الخراف غير المباعة في جميع البركسات،
                // لكن يتم التحقق من البركس عند حفظ الفاتورة.
                if (barnId.HasValue)
                    query = query.Where(s => s.BarnId == barnId.Value);
            }
            else
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

                if (user?.BarnId == null)
                {
                    ViewBag.SheepList = new SelectList(
                        Enumerable.Empty<SelectListItem>());

                    return;
                }

                query = query.Where(s => s.BarnId == user.BarnId.Value);
            }

            var sheepList = await query
                .OrderBy(s => s.TagNumber)
                .Select(s => new
                {
                    s.Id,
                    s.TagNumber,
                    s.Name,
                    s.BarnId
                })
                .ToListAsync();

            var options = sheepList.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = string.IsNullOrWhiteSpace(s.Name)
                    ? s.TagNumber
                    : s.TagNumber + " - " + s.Name
            }).ToList();

            ViewBag.SheepList = new SelectList(options, "Value", "Text");
        }
    }
}
