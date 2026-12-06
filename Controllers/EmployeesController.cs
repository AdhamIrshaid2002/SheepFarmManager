
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using sheep.Data;
using sheep.Models;

namespace sheep.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public EmployeesController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // تحميل البركسات في القائمة
        private async Task LoadBarnsAsync(CreateEmployeeViewModel model)
        {
            model.Barns = await _context.Barns
                .OrderBy(b => b.Name)
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = b.Name
                })
                .ToListAsync();
        }

        // صفحة إنشاء موظف
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateEmployeeViewModel();
            await LoadBarnsAsync(model);
            return View(model);
        }

        // حفظ حساب الموظف
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateEmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadBarnsAsync(model);
                return View(model);
            }

            var existingUser =
                await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "هذا البريد الإلكتروني مستخدم بالفعل.");

                await LoadBarnsAsync(model);
                return View(model);
            }

            // التأكد من وجود البركس
            var barn = await _context.Barns.FindAsync(model.BarnId);

            if (barn == null)
            {
                ModelState.AddModelError(
                    nameof(model.BarnId),
                    "البركس المحدد غير موجود.");

                await LoadBarnsAsync(model);
                return View(model);
            }

            // منع تعيين أكثر من موظف للبركس نفسه
            var barnAlreadyAssigned = await _userManager.Users
                .AnyAsync(u => u.BarnId == model.BarnId);

            if (barnAlreadyAssigned)
            {
                ModelState.AddModelError(
                    nameof(model.BarnId),
                    "هذا البركس معيّن لموظف آخر بالفعل.");

                await LoadBarnsAsync(model);
                return View(model);
            }

            var employee = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                BarnId = model.BarnId,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(
                employee, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error.Description);
                }

                await LoadBarnsAsync(model);
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(
                employee, "Employee");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(employee);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error.Description);
                }

                await LoadBarnsAsync(model);
                return View(model);
            }

            TempData["SuccessMessage"] =
                "تم إنشاء حساب الموظف وربطه بالبركس بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // قائمة الموظفين
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _userManager.Users
                .Include(u => u.Barn)
                .Where(u => u.BarnId != null)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var employeeList = new List<ApplicationUser>();

            foreach (var employee in employees)
            {
                if (await _userManager.IsInRoleAsync(employee, "Employee"))
                {
                    employeeList.Add(employee);
                }
            }

            return View(employeeList);
        }

        // صفحة تغيير كلمة مرور موظف
        [HttpGet]
        public async Task<IActionResult> ChangePassword(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null ||
                !await _userManager.IsInRoleAsync(user, "Employee"))
                return NotFound();

            var model = new ChangeUserPasswordViewModel
            {
                UserId = user.Id,
                Email = user.Email
            };

            return View(model);
        }

        // حفظ كلمة المرور الجديدة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangeUserPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null ||
                !await _userManager.IsInRoleAsync(user, "Employee"))
                return NotFound();

            var token =
                await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(
                user, token, model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error.Description);
                }

                model.Email = user.Email;
                return View(model);
            }

            TempData["SuccessMessage"] =
                "تم تغيير كلمة مرور الموظف بنجاح.";

            return RedirectToAction(nameof(Index));
        }
    }
}
