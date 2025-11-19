using System.ComponentModel.DataAnnotations;

namespace PassportSystem.Web.Models
{
    public class Passport
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имя обязательно")]
        public string FirstName { get; set; } = string.Empty;

        public string MiddleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Серия обязательна")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "Серия должна содержать 4 цифры")]
        public string Series { get; set; } = string.Empty;

        [Required(ErrorMessage = "Номер обязателен")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Номер должен содержать 6 цифр")]
        public string Number { get; set; } = string.Empty;

        public string Status { get; set; } = "active"; // active, inactive, not_found
    }
}