
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;

namespace sheep.Controllers
{
    [Authorize(Roles = "Employee")]
    public class AlertsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AlertsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || user.BarnId == null)
            {
                return Forbid();
            }

            // جلب الأغنام الموجودة في بركس الموظف الحالي فقط
            var sheepList = await _context.Sheep
                .AsNoTracking()
                .Where(s =>
                    s.BarnId == user.BarnId &&
                    s.IsPregnant &&
                    s.PregnancyStartDate != null)
                .Select(s => new
                {
                    s.Id,
                    s.TagNumber,
                    s.Name,
                    PregnancyStartDate = s.PregnancyStartDate!.Value
                })
                .ToListAsync();

            var alerts = new List<ScheduleAlertViewModel>();

            foreach (var sheep in sheepList)
            {
                var startDate = sheep.PregnancyStartDate.Date;

                // تنبيه لقاح تثبيت الحمل بعد 90 يومًا
                alerts.Add(new ScheduleAlertViewModel
                {
                    SheepId = sheep.Id,
                    TagNumber = sheep.TagNumber,
                    SheepName = sheep.Name,
                    AlertType = "لقاح تثبيت الحمل",
                    DueDate = startDate.AddDays(90)
                });

                // تنبيه الولادة المتوقعة بعد 150 يومًا
                alerts.Add(new ScheduleAlertViewModel
                {
                    SheepId = sheep.Id,
                    TagNumber = sheep.TagNumber,
                    SheepName = sheep.Name,
                    AlertType = "الولادة المتوقعة",
                    DueDate = startDate.AddDays(150)
                });
            }

            var orderedAlerts = alerts
                .OrderBy(a => a.DueDate)
                .ThenBy(a => a.TagNumber)
                .ToList();

            return View(orderedAlerts);
        }
    }
}
