
using System;
using System.Collections.Generic;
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
    [Authorize(Roles = "Employee")]
    public class SheepController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SheepController(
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

        // عرض الأغنام الموجودة فعليًا في البركس
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
            {
                TempData["ErrorMessage"] =
                    "لم يتم تعيين بركس لحسابك. يرجى مراجعة المدير.";

                return View(new List<Sheep>());
            }

            var sheepList = await _context.Sheep
                .Where(s =>
                    s.BarnId == user.BarnId &&
                    !s.IsSold)
                .OrderBy(s => s.TagNumber)
                .ToListAsync();

            return View(sheepList);
        }

        // صفحة إضافة خروف
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
            {
                TempData["ErrorMessage"] =
                    "لا يمكنك إضافة أغنام قبل تعيين بركس لحسابك.";

                return RedirectToAction(nameof(Index));
            }

            return View("Create");
        }

        // حفظ خروف جديد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sheep model)
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            model.BarnId = user.BarnId.Value;
            model.Barn = null;
            model.IsSold = false;
            model.SaleDate = null;

            if (!ModelState.IsValid)
                return View("Create", model);

            var tagExists = await _context.Sheep.AnyAsync(s =>
                s.BarnId == user.BarnId &&
                s.TagNumber == model.TagNumber);

            if (tagExists)
            {
                ModelState.AddModelError(
                    nameof(model.TagNumber),
                    "هذا الرقم التعريفي مستخدم في بركسك.");

                return View("Create", model);
            }

            if (!model.IsPregnant)
                model.PregnancyStartDate = null;

            _context.Sheep.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تمت إضافة الخروف بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // صفحة تعديل الخروف
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            var sheep = await _context.Sheep
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.Id == id &&
                    s.BarnId == user.BarnId &&
                    !s.IsSold);

            if (sheep == null)
                return NotFound();

            return View(sheep);
        }

        // حفظ التعديلات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Sheep model)
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            var sheep = await _context.Sheep.FirstOrDefaultAsync(s =>
                s.Id == id &&
                s.BarnId == user.BarnId &&
                !s.IsSold);

            if (sheep == null)
                return NotFound();

            var tagExists = await _context.Sheep.AnyAsync(s =>
                s.BarnId == user.BarnId &&
                s.TagNumber == model.TagNumber &&
                s.Id != id);

            if (tagExists)
            {
                ModelState.AddModelError(
                    nameof(model.TagNumber),
                    "هذا الرقم التعريفي مستخدم لخروف آخر في بركسك.");
            }

            if (!ModelState.IsValid)
            {
                model.Id = id;
                model.BarnId = user.BarnId;
                return View(model);
            }

            sheep.TagNumber = model.TagNumber;
            sheep.Name = model.Name;
            sheep.Gender = model.Gender;
            sheep.DateOfBirth = model.DateOfBirth;
            sheep.PurchaseDate = model.PurchaseDate;
            sheep.PurchasePrice = model.PurchasePrice;
            sheep.IsPregnant = model.IsPregnant;
            sheep.PregnancyStartDate = model.IsPregnant
                ? model.PregnancyStartDate
                : null;
            sheep.HealthStatus = model.HealthStatus;
            sheep.Notes = model.Notes;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "تم تعديل بيانات الخروف بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // صفحة تأكيد الحذف
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            var sheep = await _context.Sheep
                .AsNoTracking()
                .FirstOrDefaultAsync(s =>
                    s.Id == id &&
                    s.BarnId == user.BarnId &&
                    !s.IsSold);

            if (sheep == null)
                return NotFound();

            return View(sheep);
        }

        // تنفيذ الحذف بعد التأكيد
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            var sheep = await _context.Sheep.FirstOrDefaultAsync(s =>
                s.Id == id &&
                s.BarnId == user.BarnId &&
                !s.IsSold);

            if (sheep == null)
                return NotFound();

            bool hasSale = await _context.SaleItems
                .AnyAsync(i => i.SheepId == id);

            bool hasVaccinations = await _context.SheepVaccinations
                .AnyAsync(v => v.SheepId == id);

            bool hasBirthRecords = await _context.Set<BirthRecord>()
                .AnyAsync(b => b.MotherSheepId == id);

            if (hasSale || hasVaccinations || hasBirthRecords)
            {
                TempData["ErrorMessage"] =
                    "لا يمكن حذف هذا الخروف لارتباطه بسجلات بيع أو تطعيم أو ولادة.";

                return RedirectToAction(nameof(Index));
            }

            _context.Sheep.Remove(sheep);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تم حذف الخروف بنجاح.";

            return RedirectToAction(nameof(Index));
        }

        // صفحة تسجيل ولادة جديدة
        [HttpGet]
        public async Task<IActionResult> Birth()
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            await LoadPregnantSheepAsync(user.BarnId.Value);

            return View(new BirthRecord
            {
                BirthDate = DateTime.Today,
                NumberOfLambs = 1
            });
        }

        // حفظ الولادة وإضافة المواليد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Birth(
            int motherSheepId,
            DateTime birthDate,
            int numberOfLambs,
            string[] genders,
            string? notes)
        {
            var user = await GetCurrentEmployeeAsync();

            if (user == null)
                return Challenge();

            if (user.BarnId == null)
                return Forbid();

            // التحقق من التاريخ
            if (birthDate == default)
            {
                ModelState.AddModelError(
                    "birthDate",
                    "يرجى تحديد تاريخ الولادة.");
            }
            else if (birthDate.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    "birthDate",
                    "تاريخ الولادة لا يمكن أن يكون في المستقبل.");
            }

            // التحقق من عدد المواليد
            if (numberOfLambs < 1 || numberOfLambs > 10)
            {
                ModelState.AddModelError(
                    "numberOfLambs",
                    "عدد المواليد يجب أن يكون من 1 إلى 10.");
            }

            // التحقق من جنس كل مولود
            if (genders == null ||
                genders.Length != numberOfLambs ||
                genders.Any(g => g != "ذكر" && g != "أنثى"))
            {
                ModelState.AddModelError(
                    "genders",
                    "يرجى تحديد جنس كل مولود بشكل صحيح.");
            }

            if (notes != null && notes.Length > 500)
            {
                ModelState.AddModelError(
                    "notes",
                    "الملاحظات يجب ألا تتجاوز 500 حرف.");
            }

            // التأكد أن الأم حامل وتنتمي إلى بركس المستخدم
            var mother = await _context.Sheep.FirstOrDefaultAsync(s =>
                s.Id == motherSheepId &&
                s.BarnId == user.BarnId &&
                !s.IsSold &&
                s.IsPregnant);

            if (mother == null)
            {
                ModelState.AddModelError(
                    "motherSheepId",
                    "النعجة غير موجودة في بركسك أو ليست مسجلة كحامل.");
            }

            if (!ModelState.IsValid)
            {
                await LoadPregnantSheepAsync(user.BarnId.Value);

                return View(new BirthRecord
                {
                    BirthDate = birthDate,
                    NumberOfLambs = numberOfLambs,
                    MotherSheepId = motherSheepId,
                    Notes = notes
                });
            }

            if (mother == null || genders == null)
                return BadRequest();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // حفظ سجل الولادة
                var birthRecord = new BirthRecord
                {
                    MotherSheepId = mother.Id,
                    BarnId = user.BarnId.Value,
                    BirthDate = birthDate.Date,
                    NumberOfLambs = numberOfLambs,
                    Notes = notes
                };

                _context.Set<BirthRecord>().Add(birthRecord);

                // نبدأ من عدد السجلات الحالي، ثم نتجاوز أي رقم مستخدم
                var nextTagNumber = await _context.Sheep
                    .CountAsync(s => s.BarnId == user.BarnId) + 1;

                for (int i = 0; i < numberOfLambs; i++)
                {
                    string tagNumber;

                    do
                    {
                        tagNumber =
                            $"L{user.BarnId}-{nextTagNumber:0000}";

                        nextTagNumber++;
                    }
                    while (await _context.Sheep.AnyAsync(s =>
                        s.BarnId == user.BarnId &&
                        s.TagNumber == tagNumber));

                    var lamb = new Sheep
                    {
                        TagNumber = tagNumber,
                        Name = null,
                        Gender = genders[i],
                        DateOfBirth = birthDate.Date,
                        PurchaseDate = null,
                        PurchasePrice = 0,
                        IsSold = false,
                        SaleDate = null,
                        IsPregnant = false,
                        PregnancyStartDate = null,
                        HealthStatus = "سليم",
                        Notes = $"مولود من الأم رقم {mother.TagNumber}",
                        BarnId = user.BarnId.Value
                    };

                    _context.Sheep.Add(lamb);
                }

                // تحديث حالة الأم
                mother.IsPregnant = false;
                mother.PregnancyStartDate = null;

                // حفظ سجل الولادة والمواليد وحالة الأم معًا
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    $"تم تسجيل الولادة وإضافة {numberOfLambs} مولود إلى قائمة الأغنام.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                // طباعة تفاصيل الخطأ في Terminal
                Console.WriteLine("خطأ أثناء تسجيل الولادة:");
                Console.WriteLine(ex.ToString());

                TempData["ErrorMessage"] =
                    "فشل تسجيل الولادة. راجع Terminal لمعرفة السبب.";

                return RedirectToAction(nameof(Birth));
            }
        }

        // تحميل النعاج الحوامل التابعة لبركس المستخدم
        private async Task LoadPregnantSheepAsync(int barnId)
        {
            ViewBag.PregnantSheep = await _context.Sheep
                .Where(s =>
                    s.BarnId == barnId &&
                    !s.IsSold &&
                    s.IsPregnant)
                .OrderBy(s => s.TagNumber)
                .ToListAsync();
        }
    }
}
