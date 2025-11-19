using Microsoft.EntityFrameworkCore;
using PassportSystem.Web.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PassportSystem.Web.Data
{
    public class PassportDbContext : DbContext
    {
        public PassportDbContext(DbContextOptions<PassportDbContext> options) : base(options) { }

        public DbSet<Passport> Passports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Добавляем тестовые данные
            modelBuilder.Entity<Passport>().HasData(
                new Passport { Id = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Series = "4511", Number = "123456", Status = "active" },
                new Passport { Id = 2, LastName = "Петрова", FirstName = "Мария", MiddleName = "Сергеевна", Series = "4612", Number = "654321", Status = "active" },
                new Passport { Id = 3, LastName = "Сидоров", FirstName = "Алексей", MiddleName = "Петрович", Series = "4713", Number = "789012", Status = "inactive" },
                new Passport { Id = 4, LastName = "Козлова", FirstName = "Ольга", MiddleName = "Владимировна", Series = "4814", Number = "345678", Status = "active" },
                new Passport { Id = 5, LastName = "Никитин", FirstName = "Дмитрий", MiddleName = "Сергеевич", Series = "4915", Number = "901234", Status = "inactive" },
                new Passport { Id = 6, LastName = "Фролов", FirstName = "Михаил", MiddleName = "Александрович", Series = "5016", Number = "567890", Status = "active" },
                new Passport { Id = 7, LastName = "Орлова", FirstName = "Елена", MiddleName = "Викторовна", Series = "5117", Number = "234567", Status = "active" },
                new Passport { Id = 8, LastName = "Громов", FirstName = "Андрей", MiddleName = "Николаевич", Series = "5218", Number = "890123", Status = "inactive" },
                new Passport { Id = 9, LastName = "Васнецова", FirstName = "Анна", MiddleName = "Дмитриевна", Series = "5319", Number = "456789", Status = "active" },
                new Passport { Id = 10, LastName = "Лебедев", FirstName = "Сергей", MiddleName = "Олегович", Series = "5420", Number = "012345", Status = "active" }
            );
        }
    }
}