namespace PassportSystem.App
{
    public static class PassportStatus
    {
        public const string Valid = "✅ Действительный";
        public const string Invalid = "❌ Недействительный";
        public const string NotChecked = "⏳ Не проверен";
        public const string NotFound = "🔍 Не найден";
        public const string Warning = "⚠️ Требует проверки";

        public static string GetStatusColor(string status)
        {
            return status switch
            {
                Valid => "#4CAF50",
                Invalid => "#F44336",
                NotFound => "#FF9800",
                Warning => "#FFC107",
                NotChecked => "#9E9E9E",
                _ => "#9E9E9E"
            };
        }

        public static string GetStatusText(string status)
        {
            return status switch
            {
                Valid => "✅ Действительный",
                Invalid => "❌ Недействительный",
                NotFound => "⚠️ Данные не найдены",
                Warning => "⚠️ Требует проверки",
                NotChecked => "⏳ Не проверен",
                _ => "❓ Неизвестно"
            };
        }
    }
}