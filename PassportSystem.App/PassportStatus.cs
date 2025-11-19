namespace PassportSystem.App
{
    public static class PassportStatus
    {
        public const string Valid = "valid";
        public const string Invalid = "invalid";
        public const string NotFound = "not_found";
        public const string NotChecked = "not_checked";
        public const string Warning = "warning";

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