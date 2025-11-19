using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PassportSystem.Web.Data;
using PassportSystem.Web.Models;

namespace PassportSystem.Web.Controllers
{
    public class PassportController : Controller
    {
        private readonly PassportDbContext _context;

        public PassportController(PassportDbContext context)
        {
            _context = context;
        }

        // GET: /Passport/Check
        public IActionResult Check()
        {
            // Всегда показываем начальный экран
            return View();
        }

        // POST: /Passport/Check/Start - переход к вводу данных
        [HttpPost]
        public IActionResult Start()
        {
            ViewBag.ShowInputForm = true;
            return View("Check");
        }

        // GET: /Passport/Check/InputForm - прямая ссылка на форму ввода
        public IActionResult InputForm()
        {
            ViewBag.ShowInputForm = true;
            ViewBag.ShowResult = false;
            ViewBag.Result = null;
            return View("Check");
        }
        // POST: /Passport/Check/Verify - проверка паспорта
        [HttpPost]
        public async Task<IActionResult> Verify(string series, string number, string lastName, string firstName)
        {
            ViewBag.ShowResult = true;

            // Ищем паспорт в базе
            var passport = await _context.Passports
                .FirstOrDefaultAsync(p => p.Series == series && p.Number == number);

            if (passport != null)
            {
                // Проверяем совпадение ФИО
                if (passport.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase) &&
                    passport.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase))
                {
                    ViewBag.Result = new
                    {
                        Series = passport.Series,
                        Number = passport.Number,
                        Status = GetStatusText(passport.Status),
                        StatusCode = passport.Status,
                        Color = GetStatusColor(passport.Status)
                    };
                }
                else
                {
                    ViewBag.Result = new
                    {
                        Series = series,
                        Number = number,
                        Status = "ФИО не совпадают",
                        StatusCode = "mismatch",
                        Color = "warning"
                    };
                }
            }
            else
            {
                ViewBag.Result = new
                {
                    Series = series,
                    Number = number,
                    Status = "Паспорт не найден",
                    StatusCode = "not_found",
                    Color = "danger"
                };
            }

            return View("Check");
        }

        private string GetStatusText(string status)
        {
            return status switch
            {
                "active" => "Действительный",
                "inactive" => "Недействительный",
                _ => "Неизвестный статус"
            };
        }

        private string GetStatusColor(string status)
        {
            return status switch
            {
                "active" => "success",
                "inactive" => "danger",
                "mismatch" => "warning",
                "not_found" => "secondary",
                _ => "secondary"
            };
        }
    }
}