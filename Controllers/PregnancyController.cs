
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;

namespace sheep.Controllers
{
    [Authorize(Roles = "Employee")]
    public class PregnancyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PregnancyController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // عرض أغنام بركس الموظف وحالة الحمل
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
            {
                TempData["ErrorMessage"] =
                    "لم يتم تعيين بركس لحسابك. يرجى مراجعة المدير.";

                return View(new List<PregnancySheepViewModel>());
            }

            var sheepList = await _context.Sheep
                .AsNoTracking()
                .Where(s => s.BarnId == user.BarnId)
                .OrderBy(s => s.TagNumber)
                .Select(s => new PregnancySheepViewModel
                {
                    Id = s.Id,
                    TagNumber = s.TagNumber,
                    Name = s.Name,
                    IsPregnant = s.IsPregnant,
                    PregnancyStartDate = s.PregnancyStartDate
                })
                .ToListAsync();

            return View(sheepList);
        }

        // صفحة تسجيل الحمل أو تعديل بياناته
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            var sheep = await _context.Sheep
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.Id == id &&
                    s.BarnId == user.BarnId);

            if (sheep == null)
                return NotFound();

            var model = new PregnancyEditViewModel
            {
                Id = sheep.Id,
                TagNumber = sheep.TagNumber,
                Name = sheep.Name,
                IsPregnant = sheep.IsPregnant,
                PregnancyStartDate = sheep.PregnancyStartDate
            };

            return View(model);
        }

        // حفظ بيانات الحمل
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            PregnancyEditViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            // التحقق من ملكية الخروف للبركس قبل الحفظ
            var sheep = await _context.Sheep.FirstOrDefaultAsync(s =>
                s.Id == id &&
                s.BarnId == user.BarnId);

            if (sheep == null)
                return NotFound();

            if (id != model.Id)
                return BadRequest();

            if (model.IsPregnant && !model.PregnancyStartDate.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.PregnancyStartDate),
                    "يرجى تحديد تاريخ بداية الحمل.");
            }

            if (model.IsPregnant &&
                model.PregnancyStartDate.HasValue &&
                model.PregnancyStartDate.Value.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.PregnancyStartDate),
                    "تاريخ بداية الحمل لا يمكن أن يكون في المستقبل.");
            }

            if (!ModelState.IsValid)
            {
                // إعادة البيانات المعروضة من قاعدة البيانات
                model.TagNumber = sheep.TagNumber;
                model.Name = sheep.Name;

                return View(model);
            }

            sheep.IsPregnant = model.IsPregnant;

            sheep.PregnancyStartDate = model.IsPregnant
                ? model.PregnancyStartDate!.Value.Date
                : null;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = model.IsPregnant
                ? "تم حفظ بيانات الحمل وحساب موعد الولادة المتوقع."
                : "تم إلغاء تسجيل الحمل.";

            return RedirectToAction(nameof(Index));
        }
    }
}
