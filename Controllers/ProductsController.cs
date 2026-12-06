using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;

namespace sheep.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // التحقق من أن المنتج يتبع البركس المسموح للمستخدم
        private async Task<bool> CanAccessBarnAsync(int barnId)
        {
            if (User.IsInRole("Admin"))
            {
                return await _context.Barns
                    .AnyAsync(b => b.Id == barnId);
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.UserName == User.Identity!.Name);

            return user != null &&
                   user.BarnId.HasValue &&
                   user.BarnId.Value == barnId;
        }

        // عرض المنتجات
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Products
                .Include(p => p.Barn)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.UserName == User.Identity!.Name);

                if (user == null || user.BarnId == null)
                    return Forbid();

                query = query.Where(
                    p => p.BarnId == user.BarnId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search) ||
                    p.Category.Contains(search));
            }

            ViewBag.Search = search;

            return View(await query
                .OrderBy(p => p.Name)
                .ToListAsync());
        }

        // فتح صفحة إنشاء منتج
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!User.IsInRole("Admin"))
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.UserName == User.Identity!.Name);

                if (user == null || user.BarnId == null)
                    return Forbid();
            }

            return View(new Product());
        }

        // حفظ المنتج الجديد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            // الموظف لا يختار البركس من النموذج
            if (!User.IsInRole("Admin"))
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.UserName == User.Identity!.Name);

                if (user == null || user.BarnId == null)
                    return Forbid();

                product.BarnId = user.BarnId.Value;
            }
            else if (!await _context.Barns
                         .AnyAsync(b => b.Id == product.BarnId))
            {
                ModelState.AddModelError(
                    nameof(product.BarnId),
                    "يرجى اختيار بركس موجود.");
            }

            if (!ModelState.IsValid)
                return View(product);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "تم إنشاء المنتج بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        // فتح صفحة تعديل المنتج
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            if (!await CanAccessBarnAsync(product.BarnId))
                return Forbid();

            return View(product);
        }

        // حفظ تعديل المنتج
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            string Name,
            string Category,
            string Unit,
            decimal CostPrice,
            decimal SellingPrice,
            bool IsActive,
            string? Notes)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            if (!await CanAccessBarnAsync(product.BarnId))
                return Forbid();

            // تحديث الحقول المسموح بتعديلها فقط
            product.Name = Name;
            product.Category = Category;
            product.Unit = Unit;
            product.CostPrice = CostPrice;
            product.SellingPrice = SellingPrice;
            product.IsActive = IsActive;
            product.Notes = Notes;

            // التحقق من صحة البيانات
            ModelState.Clear();
            TryValidateModel(product);

            if (!ModelState.IsValid)
                return View(product);

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تعديل المنتج بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        // صفحة تأكيد الحذف
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.Barn)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            if (!await CanAccessBarnAsync(product.BarnId))
                return Forbid();

            return View(product);
        }

        // تنفيذ الحذف بعد التأكيد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            if (!await CanAccessBarnAsync(product.BarnId))
                return Forbid();

            // لا نحذف منتجًا مرتبطًا بفواتير أو حركات مخزون
            bool usedInSales = await _context.SaleItems
                .AnyAsync(i => i.ProductId == id);

            bool hasMovements = await _context.StockMovements
                .AnyAsync(m => m.ProductId == id);

            if (usedInSales || hasMovements ||
                product.QuantityInStock != 0)
            {
                TempData["Error"] =
                    "لا يمكن حذف هذا المنتج لأنه مرتبط بفواتير أو حركات مخزون أو لديه كمية متوفرة. يمكنك تعطيله بدلًا من حذفه.";

                return RedirectToAction(nameof(Index));
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "تم حذف المنتج بنجاح.";
            return RedirectToAction(nameof(Index));
        }
    }
}