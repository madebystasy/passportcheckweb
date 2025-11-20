using System;
using System.ComponentModel.DataAnnotations;

namespace PassportSystem.App.Models
{
    public class Passport
    {
        public int Id { get; set; }

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        public string MiddleName { get; set; } = string.Empty;

        [Required]
        [StringLength(4)]
        public string Series { get; set; } = string.Empty;

        [Required]
        [StringLength(6)]
        public string Number { get; set; } = string.Empty;

        // Добавьте эти свойства:
        public DateTime? BirthDate { get; set; }
        public string VerificationStatus { get; set; } = PassportStatus.NotChecked;
        public string Notes { get; set; } = string.Empty;
        public string SourceFile { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public static class PassportStatus
    {
        public const string Valid = "✅ Действительный";
        public const string Invalid = "❌ Недействительный";
        public const string NotChecked = "⏳ Не проверен";
        public const string NotFound = "🔍 Не найден";
        public const string Warning = "⚠️ Требует проверки";


        public static string GetStatusText(string status)
        {
            return status switch
            {
                Valid => "✅ Действительный",
                Invalid => "❌ Недействительный",
                NotChecked => "⏳ Не проверен",
                NotFound => "🔍 Не найден",
                Warning => "⚠️ Требует проверки",
                _ => "❓ Неизвестный статус"
            };
        }
    }
}