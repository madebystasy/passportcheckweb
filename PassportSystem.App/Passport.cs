using System;
using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel.DataAnnotations;

namespace PassportSystem.App
{
    public class Passport
    {
        [Key]
        public int Id { get; set; }

        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Series { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; } = DateTime.Now.AddYears(-30);
        public string BirthPlace { get; set; } = "Не указано";
        public DateTime IssueDate { get; set; } = DateTime.Now;
        public string DepartmentCode { get; set; } = string.Empty;
        public string VerificationStatus { get; set; } = "not_checked";
        public string Notes { get; set; } = string.Empty; // Новое поле для примечаний
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}