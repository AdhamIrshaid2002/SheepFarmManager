
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sheep.Data;
using sheep.Models;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace sheep.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // جلب المستخدم الذي سجل الدخول
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Challenge();
            }

            // إذا لم تكن للمستخدم حظيرة محددة
            if (user.BarnId == null)
            {
                ViewBag.TotalSheep = 0;
                ViewBag.PregnantSheep = 0;
                ViewBag.ExpectedBirths = 0;

                return View();
            }

            int barnId = user.BarnId.Value;

            // حساب إجمالي الأغنام غير المباعة في حظيرة المستخدم
            ViewBag.TotalSheep = await _context.Sheep
                .CountAsync(s =>
                    s.BarnId == barnId &&
                    !s.IsSold);

            // حساب الأغنام الحوامل غير المباعة
            ViewBag.PregnantSheep = await _context.Sheep
                .CountAsync(s =>
                    s.BarnId == barnId &&
                    !s.IsSold &&
                    s.IsPregnant);

            // حساب الولادات المتوقعة خلال الأيام الأربعة عشر القادمة
            // بافتراض أن مدة الحمل خمسة أشهر تقريباً
            DateTime today = DateTime.Today;
            DateTime endDate = today.AddDays(14);

            ViewBag.ExpectedBirths = await _context.Sheep
                .CountAsync(s =>
                    s.BarnId == barnId &&
                    !s.IsSold &&
                    s.IsPregnant &&
                    s.PregnancyStartDate != null &&
                    s.PregnancyStartDate.Value.AddMonths(5) >= today &&
                    s.PregnancyStartDate.Value.AddMonths(5) <= endDate);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}