using Microsoft.EntityFrameworkCore;
using PassportSystem.App.Models;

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
        //  метод для сброса ID после удаления
        public void ResetIdentity()
        {
            try
            {
                // Сбрасываем автоинкремент для таблицы Passports
                Database.ExecuteSqlRaw("DELETE FROM sqlite_sequence WHERE name='Passports'");
            }
            catch (Exception)
            {
                // Игнорируем ошибки, если таблица sqlite_sequence не существует
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Passport>(entity =>
            {
                entity.ToTable("Passports");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Notes).HasDefaultValue("");
                entity.Property(e => e.SourceFile).HasDefaultValue("");
                entity.Property(e => e.VerificationStatus).HasDefaultValue(PassportStatus.NotChecked);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            base.OnModelCreating(modelBuilder);
        }

        public void UpdateDatabase()
        {
            try
            {
                // Создаем таблицу с ВСЕМИ нужными колонками
                Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS Passports (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                LastName TEXT NOT NULL,
                FirstName TEXT NOT NULL, 
                MiddleName TEXT NOT NULL DEFAULT '',
                Series TEXT NOT NULL,
                Number TEXT NOT NULL,
                BirthDate TEXT,
                VerificationStatus TEXT NOT NULL DEFAULT 'not_checked',
                Notes TEXT NOT NULL DEFAULT '',
                SourceFile TEXT NOT NULL DEFAULT '',
                CreatedDate TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
            )");

                // Проверяем и добавляем отсутствующие колонки
                TryAddColumn("BirthDate", "TEXT");
                TryAddColumn("VerificationStatus", "TEXT DEFAULT 'not_checked'");
                TryAddColumn("Notes", "TEXT DEFAULT ''");
                TryAddColumn("SourceFile", "TEXT DEFAULT ''");
                TryAddColumn("CreatedDate", "TEXT DEFAULT CURRENT_TIMESTAMP");
            }
            catch (Exception)
            {
                // Если не получилось, пересоздаем таблицу
                Database.EnsureDeleted();
                Database.EnsureCreated();
            }
        }

        private void TryAddColumn(string columnName, string columnType)
        {
            try
            {
                // Проверяем существует ли колонка
                var columnExists = Database.SqlQueryRaw<int>($@"
            SELECT COUNT(*) FROM pragma_table_info('Passports') 
            WHERE name = '{columnName}'").FirstOrDefault() > 0;

                if (!columnExists)
                {
                    // Добавляем колонку если её нет
                    Database.ExecuteSqlRaw($"ALTER TABLE Passports ADD COLUMN {columnName} {columnType}");
                }
            }
            catch
            {
                // Игнорируем ошибки добавления колонок
            }
        }
    }
}