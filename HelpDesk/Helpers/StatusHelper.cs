using System.Collections.Generic;

namespace HelpDesk.Helpers
{
    /// <summary>
    /// Списки статусов, приоритетов и категорий.
    /// Вынесены в одно место, чтобы окна не дублировали строки руками.
    /// </summary>
    public static class StatusHelper
    {
        public const string All = "Все";
        public const string New = "Новая";
        public const string InProgress = "В работе";
        public const string Done = "Выполнена";
        public const string Rejected = "Отклонена";

        public static IList<string> Statuses { get; } = new List<string>
        {
            New, InProgress, Done, Rejected
        };

        public static IList<string> StatusesWithAll { get; } = new List<string>
        {
            All, New, InProgress, Done, Rejected
        };

        public static IList<string> Categories { get; } = new List<string>
        {
            "Оборудование", "Программное обеспечение", "Сеть", "Учётная запись", "Периферия", "Другое"
        };

        public static IList<string> Priorities { get; } = new List<string>
        {
            "Низкий", "Средний", "Высокий"
        };
    }
}