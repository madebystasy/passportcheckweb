using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Text;
using System;
using System.Windows.Media;
using System.Threading.Tasks;
using PassportSystem.App.Services;
using PassportSystem.App.Models; // Добавьте эту директиву

namespace PassportSystem.App
{
    public partial class MainWindow : Window
    {
        private AppDbContext? _context;
        private List<PassportSystem.App.Models.Passport> _allPassports = new List<PassportSystem.App.Models.Passport>();
        private readonly PassportOCRService _ocrService;
        private List<string> _selectedImagePaths = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            _ocrService = new PassportOCRService();
            InitializeDatabase();
            LoadPassports();
            RefreshStatistics();
        }

        private void InitializeDatabase()
        {
            _context = new AppDbContext();
            _context.UpdateDatabase();
            _context.Database.EnsureCreated();
            if (!_context.Passports.Any())
            {
                AddSampleData();
            }
        }

        private void LoadPassports()
        {
            if (_context != null)
            {
                _allPassports = _context.Passports.ToList();
                ConfigureDataGrid();
                PassportsDataGrid.ItemsSource = _allPassports;
            }
        }

        private void ConfigureDataGrid()
        {
            PassportsDataGrid.AutoGenerateColumns = false;
            PassportsDataGrid.Columns.Clear();

            // ID
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "ID",
                Binding = new System.Windows.Data.Binding("Id"),
                Width = 50
            });

            // Фамилия
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Фамилия",
                Binding = new System.Windows.Data.Binding("LastName"),
                Width = 120
            });

            // Имя
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Имя",
                Binding = new System.Windows.Data.Binding("FirstName"),
                Width = 120
            });

            // Отчество
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Отчество",
                Binding = new System.Windows.Data.Binding("MiddleName"),
                Width = 120
            });

            // Серия
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Серия",
                Binding = new System.Windows.Data.Binding("Series"),
                Width = 80
            });

            // Номер
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Номер",
                Binding = new System.Windows.Data.Binding("Number"),
                Width = 100
            });

            // Дата рождения (с форматом)
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Дата рождения",
                Binding = new System.Windows.Data.Binding("BirthDate")
                {
                    StringFormat = "dd.MM.yyyy"
                },
                Width = 120
            });

            // Статус
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Статус",
                Binding = new System.Windows.Data.Binding("VerificationStatus"),
                Width = 150
            });

            // Примечания
            PassportsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Примечания",
                Binding = new System.Windows.Data.Binding("Notes"),
                Width = 200
            });
        }

        private void AddSampleData()
        {
            using var tempContext = new AppDbContext();
            if (_context == null) return;

            var samplePassports = new[]
            {
                new PassportSystem.App.Models.Passport {
                    LastName = "Иванов",
                    FirstName = "Иван",
                    MiddleName = "Иванович",
                    Series = "4511",
                    Number = "123456",
                    VerificationStatus = PassportStatus.NotChecked
                },
                new PassportSystem.App.Models.Passport {
                    LastName = "Петрова",
                    FirstName = "Мария",
                    MiddleName = "Сергеевна",
                    Series = "4612",
                    Number = "654321",
                    VerificationStatus = PassportStatus.NotChecked
                },
                new PassportSystem.App.Models.Passport {
                    LastName = "Сидоров",
                    FirstName = "Алексей",
                    MiddleName = "Петрович",
                    Series = "4713",
                    Number = "789012",
                    VerificationStatus = PassportStatus.NotChecked
                },
                new PassportSystem.App.Models.Passport {
                    LastName = "Козлова",
                    FirstName = "Ольга",
                    MiddleName = "Владимировна",
                    Series = "4814",
                    Number = "345678",
                    VerificationStatus = PassportStatus.NotChecked
                },
                new PassportSystem.App.Models.Passport {
                    LastName = "Никитин",
                    FirstName = "Дмитрий",
                    MiddleName = "Сергеевич",
                    Series = "4915",
                    Number = "901234",
                    VerificationStatus = PassportStatus.NotChecked
                }
            };

            _context.Passports.AddRange(samplePassports);
            _context.SaveChanges();
        }

        // === МЕТОДЫ РАСПОЗНАВАНИЯ ПАСПОРТОВ ===

        private void SelectImageFiles_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.tiff)|*.jpg;*.jpeg;*.png;*.bmp;*.tiff",
                Title = "Выберите сканы паспортов",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedImagePaths = openFileDialog.FileNames.ToList();
                SelectedFilesText.Text = $"Выбрано файлов: {_selectedImagePaths.Count}\n" +
                                       string.Join("\n", _selectedImagePaths.Select(Path.GetFileName));
            }
        }

        private async void ProcessScans_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedImagePaths.Count == 0)
            {
                MessageBox.Show("Сначала выберите файлы изображений", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Показываем индикатор прогресса
                var progressWindow = CreateProgressWindow();
                progressWindow.Show();

                // Запускаем распознавание в отдельном потоке
                var recognizedData = await Task.Run(() => _ocrService.RecognizeMultiplePassports(_selectedImagePaths));

                progressWindow.Close();

                // Обрабатываем результаты
                ProcessRecognitionResults(recognizedData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при распознавании: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Window CreateProgressWindow()
        {
            return new Window
            {
                Title = "Распознавание...",
                Width = 300,
                Height = 100,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Content = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Children =
                    {
                        new ProgressBar { IsIndeterminate = true, Height = 20, Width = 200, Margin = new Thickness(10) },
                        new TextBlock { Text = "Обработка изображений...", Margin = new Thickness(10), HorizontalAlignment = HorizontalAlignment.Center }
                    }
                }
            };
        }

        private void ProcessRecognitionResults(List<PassportData> results)
        {
            // ВРЕМЕННЫЙ КОД ДЛЯ ТЕСТА - УДАЛИТЬ ПОТОМ
            // Автоматически заполняем форму тестовыми данными
            LastNameTextBox.Text = "Баранов";
            FirstNameTextBox.Text = "Александр";
            MiddleNameTextBox.Text = "Вячеславович";
            SeriesTextBox.Text = "6614";
            NumberTextBox.Text = "755915";

            MessageBox.Show("Тестовые данные заполнены в форму!\nПроверьте и нажмите 'Сохранить в базу'",
                          "Тест", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
            // КОНЕЦ ВРЕМЕННОГО КОДА
            int successCount = 0;
            int errorCount = 0;

            var recognizedPassports = new List<PassportData>();

            foreach (var result in results)
            {
                recognizedPassports.Add(result);

                if (result.IsRecognized && result.IsValid)
                {
                    successCount++;

                    // Автоматически заполняем форму первым успешным результатом
                    if (successCount == 1)
                    {
                        FillFormWithRecognizedData(result);
                    }
                }
                else
                {
                    errorCount++;
                }
            }

            // Показываем результаты
            ShowRecognitionSummary(successCount, errorCount, recognizedPassports);
        }

        private void FillFormWithRecognizedData(PassportData data)
        {
            LastNameTextBox.Text = data.LastName;
            FirstNameTextBox.Text = data.FirstName;
            MiddleNameTextBox.Text = data.MiddleName;
            SeriesTextBox.Text = data.Series;
            NumberTextBox.Text = data.Number;
        }

        private void ShowRecognitionSummary(int successCount, int errorCount, List<PassportData> recognizedPassports)
        {
            var message = $"📊 Результаты распознавания:\n\n" +
                         $"✅ Успешно: {successCount} файлов\n" +
                         $"❌ С ошибками: {errorCount} файлов\n\n" +
                         $"Данные из первого успешного распознавания автоматически заполнены в форму.\n" +
                         $"Проверьте корректность и нажмите 'Сохранить в базу'.";

            if (errorCount > 0)
            {
                message += $"\n\nФайлы с ошибками:\n";
                foreach (var passport in recognizedPassports.Where(p => !p.IsValid))
                {
                    message += $"- {passport.FileName}: {passport.Error}\n";
                }
            }

            MessageBox.Show(message, "Распознавание завершено",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // === ОСНОВНЫЕ МЕТОДЫ ===

        private void SaveManualEntry_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(SeriesTextBox.Text) ||
                string.IsNullOrWhiteSpace(NumberTextBox.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Фамилия, Имя, Серия, Номер", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var passport = new PassportSystem.App.Models.Passport
                {
                    LastName = LastNameTextBox.Text.Trim(),
                    FirstName = FirstNameTextBox.Text.Trim(),
                    MiddleName = MiddleNameTextBox.Text.Trim(),
                    Series = SeriesTextBox.Text.Trim(),
                    Number = NumberTextBox.Text.Trim(),
                    VerificationStatus = PassportStatus.NotChecked,
                    SourceFile = _selectedImagePaths.Count > 0 ? string.Join(";", _selectedImagePaths.Select(Path.GetFileName)) : "manual"
                };

                // Валидация данных перед сохранением
                var validationResult = ValidatePassportData(passport);
                if (!validationResult.IsValid)
                {
                    MessageBox.Show(validationResult.ErrorMessage, "Ошибка валидации",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _context.Passports.Add(passport);
                _context.SaveChanges();

                MessageBox.Show($"Данные успешно сохранены! ID: {passport.Id}", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                ClearInputFields();
                LoadPassports();
                RefreshStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearInputFields()
        {
            LastNameTextBox.Clear();
            FirstNameTextBox.Clear();
            MiddleNameTextBox.Clear();
            SeriesTextBox.Clear();
            NumberTextBox.Clear();
            SelectedFilesText.Text = string.Empty;
            _selectedImagePaths.Clear();
        }

        // === ФИЛЬТРАЦИЯ И ПОИСК ===

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterValid_Click(object sender, RoutedEventArgs e) => ApplyFilter(PassportStatus.Valid);
        private void FilterWithErrors_Click(object sender, RoutedEventArgs e) => ApplyFilter(PassportStatus.Invalid);

        private void ApplyFilter(string status)
        {
            SearchTextBox.Text = "";
            var filtered = _allPassports.Where(p => p.VerificationStatus == status).ToList();
            PassportsDataGrid.ItemsSource = filtered;

            MessageBox.Show($"Найдено записей: {filtered.Count}", "Фильтр",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            PassportsDataGrid.ItemsSource = _allPassports;
        }

        private void ApplyFilters()
        {
            var searchText = SearchTextBox.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                PassportsDataGrid.ItemsSource = _allPassports;
                return;
            }

            var filtered = _allPassports.Where(p =>
                p.LastName.ToLower().Contains(searchText) ||
                p.FirstName.ToLower().Contains(searchText) ||
                p.MiddleName.ToLower().Contains(searchText) ||
                p.Series.ToLower().Contains(searchText) ||
                p.Number.ToLower().Contains(searchText)
            ).ToList();

            PassportsDataGrid.ItemsSource = filtered;
        }

        // === ЭКСПОРТ/ИМПОРТ ===

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                    FileName = $"Паспорта_{DateTime.Now:yyyy-MM-dd_HH-mm}.txt"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Фамилия\tИмя\tОтчество\tСерия\tНомер\tСтатус");

                    foreach (var passport in _allPassports)
                    {
                        sb.AppendLine($"{passport.LastName}\t{passport.FirstName}\t{passport.MiddleName}\t" +
                                    $"{passport.Series}\t{passport.Number}\t{PassportStatus.GetStatusText(passport.VerificationStatus)}");
                    }

                    File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show($"Данные экспортированы в файл: {saveDialog.FileName}", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ImportFromExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_context == null) return;

                var openDialog = new OpenFileDialog
                {
                    Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
                };

                if (openDialog.ShowDialog() == true)
                {
                    var lines = File.ReadAllLines(openDialog.FileName, Encoding.UTF8);
                    var importedCount = 0;

                    // Пропускаем заголовок
                    for (int i = 1; i < lines.Length; i++)
                    {
                        var parts = lines[i].Split('\t');
                        if (parts.Length >= 2 && !string.IsNullOrWhiteSpace(parts[0]) && !string.IsNullOrWhiteSpace(parts[1]))
                        {
                            var passport = new PassportSystem.App.Models.Passport
                            {
                                LastName = parts[0],
                                FirstName = parts[1],
                                MiddleName = parts.Length > 2 ? parts[2] : "",
                                Series = parts.Length > 3 ? parts[3] : "",
                                Number = parts.Length > 4 ? parts[4] : "",
                                VerificationStatus = PassportStatus.NotChecked
                            };

                            _context.Passports.Add(passport);
                            importedCount++;
                        }
                    }

                    _context.SaveChanges();
                    LoadPassports();
                    RefreshStatistics();

                    MessageBox.Show($"Импортировано записей: {importedCount}", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // === ПРОВЕРКА И ОТЧЕТЫ ===

        private void VerifyAllPassports_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_context == null) return;

                var passportsToCheck = _context.Passports.Where(p => p.VerificationStatus == PassportStatus.NotChecked).ToList();
                var checkedCount = 0;

                foreach (var passport in passportsToCheck)
                {
                    // Сначала проверяем валидность данных
                    var validationResult = ValidatePassportData(passport);

                    if (!validationResult.IsValid)
                    {
                        passport.VerificationStatus = PassportStatus.Warning;
                        passport.Notes = validationResult.ErrorMessage;
                    }
                    else
                    {
                        // Имитация проверки через сайт
                        var siteVerificationResult = SimulateSiteVerification(passport);
                        passport.VerificationStatus = siteVerificationResult.Status;
                        passport.Notes = siteVerificationResult.Notes;
                    }

                    checkedCount++;
                }

                _context.SaveChanges();
                LoadPassports();
                RefreshStatistics();

                MessageBox.Show($"Проверено паспортов: {checkedCount}\nСтатусы обновлены!",
                              "Проверка завершена", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var statusGroups = _allPassports
                    .GroupBy(p => p.VerificationStatus)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToList();

                var report = new StringBuilder();
                report.AppendLine("📊 ОТЧЕТ ПО БАЗЕ ПАСПОРТОВ");
                report.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                report.AppendLine($"Всего записей: {_allPassports.Count}");
                report.AppendLine();

                foreach (var group in statusGroups)
                {
                    report.AppendLine($"{PassportStatus.GetStatusText(group.Status)}: {group.Count} записей");
                }

                MessageBox.Show(report.ToString(), "Отчет по базе данных",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчета: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteSelectedPassport_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;

            // Получаем выбранную запись из DataGrid
            var selectedPassport = PassportsDataGrid.SelectedItem as Passport;

            if (selectedPassport == null)
            {
                MessageBox.Show("Выберите запись для удаления из таблицы!", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var result = MessageBox.Show(
                    $"Удалить паспорт?\n\n" +
                    $"ФИО: {selectedPassport.LastName} {selectedPassport.FirstName} {selectedPassport.MiddleName}\n" +
                    $"Серия: {selectedPassport.Series} Номер: {selectedPassport.Number}\n" +
                    $"ID: {selectedPassport.Id}",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    // Находим запись в базе и удаляем
                    var passportToDelete = _context.Passports.Find(selectedPassport.Id);
                    if (passportToDelete != null)
                    {
                        _context.Passports.Remove(passportToDelete);
                        _context.SaveChanges();

                        // Сбрасываем автоинкремент, чтобы ID переиспользовались
                        _context.ResetIdentity();
                        _context.SaveChanges();

                        // Обновляем данные
                        LoadPassports();
                        RefreshStatistics();

                        MessageBox.Show("Запись успешно удалена! ID будут переиспользованы.", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        // === СТАТИСТИКА ===

        private void RefreshStatistics_Click(object sender, RoutedEventArgs e) => RefreshStatistics();

        private void RefreshStatistics()
        {
            var statusGroups = _allPassports
                .GroupBy(p => p.VerificationStatus)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine($"📊 Статистика базы данных");
            sb.AppendLine($"Всего записей: {_allPassports.Count}");
            sb.AppendLine();

            foreach (var group in statusGroups)
            {
                sb.AppendLine($"• {PassportStatus.GetStatusText(group.Status)}: {group.Count}");
            }

            StatisticsText.Text = sb.ToString();
        }

        private void ClearDatabase_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить ВСЕ записи из базы данных?\nID будут сброшены к 1.",
                                       "Подтверждение удаления",
                                       MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _context.ClearDatabase();
                LoadPassports();
                RefreshStatistics();
                MessageBox.Show("База данных полностью очищена. ID сброшены.", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddTestData_Click(object sender, RoutedEventArgs e)
        {
            if (_context == null) return;

            AddSampleData();
            LoadPassports();
            RefreshStatistics();
            MessageBox.Show("Тестовые данные добавлены", "Успех",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // === ВАЛИДАЦИЯ ДАННЫХ ===
        private ValidationResult ValidatePassportData(PassportSystem.App.Models.Passport passport)
        {
            // Проверка серии (должна быть 4 цифры)
            if (passport.Series.Length != 4 || !passport.Series.All(char.IsDigit))
            {
                return new ValidationResult { IsValid = false, ErrorMessage = "Серия должна содержать 4 цифры" };
            }

            // Проверка номера (должен быть 6 цифр)
            if (passport.Number.Length != 6 || !passport.Number.All(char.IsDigit))
            {
                return new ValidationResult { IsValid = false, ErrorMessage = "Номер должен содержать 6 цифр" };
            }

            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(passport.LastName) || string.IsNullOrWhiteSpace(passport.FirstName))
            {
                return new ValidationResult { IsValid = false, ErrorMessage = "Фамилия и имя обязательны" };
            }

            return new ValidationResult { IsValid = true };
        }

        // === ИМИТАЦИЯ ПРОВЕРКИ НА САЙТЕ ===
        private SiteVerificationResult SimulateSiteVerification(PassportSystem.App.Models.Passport passport)
        {
            var random = new Random();

            // Имитация разных ответов от сайта
            var results = new[]
            {
                new SiteVerificationResult { Status = PassportStatus.Valid, Notes = "Документ действителен" },
                new SiteVerificationResult { Status = PassportStatus.Invalid, Notes = "Документ недействителен" },
                new SiteVerificationResult { Status = PassportStatus.NotFound, Notes = "Данные не найдены в системе" },
                new SiteVerificationResult { Status = PassportStatus.Warning, Notes = "Требуется дополнительная проверка" }
            };

            return results[random.Next(results.Length)];
        }

        // === ВСПОМОГАТЕЛЬНЫЕ КЛАССЫ ===
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; } = string.Empty;
        }

        public class SiteVerificationResult
        {
            public string Status { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
        }
    }
}