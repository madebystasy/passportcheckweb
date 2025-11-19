using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Tesseract;

namespace PassportSystem.App.Services
{
    public class PassportOCRService
    {
        public List<PassportData> RecognizeMultiplePassports(List<string> imagePaths)
        {
            var results = new List<PassportData>();

            foreach (var imagePath in imagePaths)
            {
                try
                {
                    var result = RecognizePassport(imagePath);
                    results.Add(result);
                }
                catch (Exception ex)
                {
                    results.Add(new PassportData
                    {
                        FileName = Path.GetFileName(imagePath),
                        Error = $"Ошибка: {ex.Message}"
                    });
                }
            }

            return results;
        }

        public PassportData RecognizePassport(string imagePath)
        {
            try
            {
                // Путь к tessdata - рядом с исполняемым файлом
                var tessDataPath = Path.Combine(Directory.GetCurrentDirectory(), "tessdata");

                using var engine = new TesseractEngine(tessDataPath, "rus", EngineMode.Default);
                using var img = Pix.LoadFromFile(imagePath);
                using var page = engine.Process(img);

                var text = page.GetText();
                var data = ParsePassportData(text);
                data.FileName = Path.GetFileName(imagePath);
                data.IsRecognized = true;

                return data;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка распознавания: {ex.Message}");
            }
        }

        private PassportData ParsePassportData(string text)
        {
            var data = new PassportData();

            if (string.IsNullOrWhiteSpace(text))
            {
                data.Error = "Не удалось распознать текст";
                return data;
            }

            // Очищаем текст
            text = Regex.Replace(text, @"\s+", " ").ToUpper();
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                // Поиск ФИО (русские буквы, минимум 2 символа)
                if (Regex.IsMatch(line, @"^[А-ЯЁ]{2,}\s+[А-ЯЁ]{2,}\s+[А-ЯЁ]{2,}$"))
                {
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 3)
                    {
                        data.LastName = parts[0];
                        data.FirstName = parts[1];
                        data.MiddleName = parts[2];
                    }
                }

                // Поиск серии и номера в формате 00 00 000000
                var passportMatch = Regex.Match(line, @"(\d{2})\s*(\d{2})\s*(\d{6})");
                if (passportMatch.Success)
                {
                    data.Series = passportMatch.Groups[1].Value + passportMatch.Groups[2].Value;
                    data.Number = passportMatch.Groups[3].Value;
                }

                // Альтернативный поиск в формате 0000 000000
                if (string.IsNullOrEmpty(data.Series))
                {
                    passportMatch = Regex.Match(line, @"(\d{4})\s*(\d{6})");
                    if (passportMatch.Success)
                    {
                        data.Series = passportMatch.Groups[1].Value;
                        data.Number = passportMatch.Groups[2].Value;
                    }
                }

                // Поиск в тексте "паспорт" и числах рядом
                if (line.Contains("ПАСПОРТ") && string.IsNullOrEmpty(data.Series))
                {
                    var digits = Regex.Matches(line, @"\d+");
                    if (digits.Count >= 2)
                    {
                        // Пытаемся найти 4 цифры для серии и 6 для номера
                        foreach (Match digit in digits)
                        {
                            if (digit.Value.Length == 4 && string.IsNullOrEmpty(data.Series))
                                data.Series = digit.Value;
                            else if (digit.Value.Length == 6 && string.IsNullOrEmpty(data.Number))
                                data.Number = digit.Value;
                        }
                    }
                }
            }

            return data;
        }
    }

    public class PassportData
    {
        public string FileName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Series { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
        public bool IsRecognized { get; set; }

        public bool IsValid => !string.IsNullOrEmpty(LastName) &&
                              !string.IsNullOrEmpty(FirstName) &&
                              !string.IsNullOrEmpty(Series) &&
                              !string.IsNullOrEmpty(Number);
    }
}