namespace HelpDesk.Models
{
    /// <summary>
    /// Пользователь системы HelpDesk.
    /// Временно хранится в памяти, позже будет загружаться из таблицы Users базы данных.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
    }
}