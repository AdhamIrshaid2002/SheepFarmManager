
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;


namespace sheep.Controllers
{
    [Authorize(Roles = "Employee")]
    public class VaccinationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VaccinationsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<ApplicationUser?> GetCurrentEmployeeAsync()
        {
            return await _userManager.GetUserAsync(User);
        }

        private async Task LoadSheepListAsync(int barnId, int? selectedSheepId = null)
        {
            var sheepList = await _context.Sheep
                .AsNoTracking()
                .Where(s => s.BarnId == barnId)
                .OrderBy(s => s.TagNumber)
                .Select(s => new
                {
                    s.Id,
                    s.TagNumber,
                    s.Name
                })
                .ToListAsync();

            var options = sheepList.Select(s => new
            {
                s.Id,
                DisplayName = string.IsNullOrWhiteSpace(s.Name)
                    ? s.TagNumber
                    : s.TagNumber + " - " + s.Name
            });

            ViewBag.SheepList = new SelectList(
                options,
                "Id",
                "DisplayName",
                selectedSheepId);
        }

        // سجل اللقاحات في بركس الموظف الحالي

        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null || user.BarnId == null)
                return Forbid();

            var vaccinations = await _context.SheepVaccinations
                .AsNoTracking()
                .Where(v => v.Sheep != null &&
                            v.Sheep.BarnId == user.BarnId)
                .OrderByDescending(v => v.AdministeredDate)
                .Select(v => new VaccinationListViewModel
                {
                    Id = v.Id,
                    SheepId = v.SheepId,
                    TagNumber = v.Sheep!.TagNumber,
                    SheepName = v.Sheep.Name,
                    VaccineName = v.VaccineName,
                    AdministeredDate = v.AdministeredDate,
                    Notes = v.Notes
                })
                .ToListAsync();

            return View(vaccinations);
        }


        // عرض نموذج إضافة لقاح
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null || user.BarnId == null)
                return Forbid();

            await LoadSheepListAsync(user.BarnId.Value);

            return View(new VaccinationCreateViewModel
            {
                AdministeredDate = DateTime.Today
            });
        }

        // حفظ اللقاح
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VaccinationCreateViewModel model)
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null || user.BarnId == null)
                return Forbid();

            // تحقق من أن الخروف تابع لبركس الموظف
            var sheepExists = await _context.Sheep.AnyAsync(s =>
                s.Id == model.SheepId &&
                s.BarnId == user.BarnId);

            if (!sheepExists)
                return NotFound();

            if (model.AdministeredDate.HasValue &&
                model.AdministeredDate.Value.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.AdministeredDate),
                    "لا يمكن تسجيل لقاح على أنه أُعطي في تاريخ مستقبلي.");
            }

            if (!ModelState.IsValid)
            {
                await LoadSheepListAsync(
                    user.BarnId.Value,
                    model.SheepId);

                return View(model);
            }

            var vaccination = new SheepVaccination
            {
                SheepId = model.SheepId,
                VaccineName = model.VaccineName.Trim(),
                AdministeredDate = model.AdministeredDate!.Value.Date,
                Notes = string.IsNullOrWhiteSpace(model.Notes)
                    ? null
                    : model.Notes.Trim()
            };

            _context.SheepVaccinations.Add(vaccination);

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تسجيل اللقاح بنجاح.";

            return RedirectToAction(nameof(Index));
        }
    }
}
