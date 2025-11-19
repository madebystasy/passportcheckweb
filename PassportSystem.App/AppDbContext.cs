using Microsoft.EntityFrameworkCore;

namespace PassportSystem.App
{
    public class AppDbContext : DbContext
    {
        public DbSet<Passport> Passports { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=passports.db");
        }

        // Метод для полной очистки базы с сбросом ID
        public void ClearDatabase()
        {
            Database.ExecuteSqlRaw("DELETE FROM Passports");
            Database.ExecuteSqlRaw("DELETE FROM sqlite_sequence WHERE name='Passports'");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Создаем таблицу с новой колонкой Notes
            modelBuilder.Entity<Passport>(entity =>
            {
                entity.ToTable("Passports");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Notes).HasDefaultValue("");
            });

            base.OnModelCreating(modelBuilder);
        }
        public void UpdateDatabase()
        {
            try
            {
                // Пытаемся добавить колонку если ее нет
                Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS Passports (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                LastName TEXT NOT NULL,
                FirstName TEXT NOT NULL, 
                MiddleName TEXT NOT NULL,
                Series TEXT NOT NULL,
                Number TEXT NOT NULL,
                BirthDate TEXT NOT NULL,
                BirthPlace TEXT NOT NULL,
                IssueDate TEXT NOT NULL,
                DepartmentCode TEXT NOT NULL,
                VerificationStatus TEXT NOT NULL,
                Notes TEXT NOT NULL DEFAULT '',
                CreatedAt TEXT NOT NULL
            )");
            }
            catch (Exception ex)
            {
                // Если не получилось, пересоздаем таблицу
                Database.EnsureDeleted();
                Database.EnsureCreated();
            }
        }
    }

}