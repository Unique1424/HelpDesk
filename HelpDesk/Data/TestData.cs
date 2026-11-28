using System;
using System.Collections.Generic;
using System.Linq;
using HelpDesk.Helpers;
using HelpDesk.Models;

namespace HelpDesk.Data
{
    /// <summary>
    /// Временные (тестовые) данные для проверки интерфейса.
    /// База данных MS SQL Server ещё не подключена, поэтому заявки и пользователи
    /// создаются прямо в памяти приложения. После подключения БД этот класс
    /// будет заменён слоем доступа к данным (ADO.NET).
    /// </summary>
    public static class TestData
    {
        public static User CreateAdmin()
        {
            return new User { Id = 1, Login = "admin", FullName = "Администратор", Role = "Администратор" };
        }

        public static List<Ticket> CreateTickets()
        {
            var today = DateTime.Today;

            return new List<Ticket>
            {
                new Ticket
                {
                    Id = 1, Category = "Сеть", Description = "Нет доступа к сети в аудитории 301",
                    Priority = "Высокий", Status = StatusHelper.New,
                    Author = "Иванов И.И.", CreatedDate = today
                },
                new Ticket
                {
                    Id = 2, Category = "Программное обеспечение", Description = "Ошибка при запуске Word",
                    Priority = "Средний", Status = StatusHelper.InProgress,
                    Author = "Петрова А.С.", CreatedDate = today
                },
                new Ticket
                {
                    Id = 3, Category = "Периферия", Description = "Принтер в 302 не печатает",
                    Priority = "Высокий", Status = StatusHelper.New,
                    Author = "Сидоров П.П.", CreatedDate = today
                },
                new Ticket
                {
                    Id = 4, Category = "Периферия", Description = "Заменить картридж в принтере 305",
                    Priority = "Низкий", Status = StatusHelper.Done,
                    Author = "Козлова М.В.", CreatedDate = today.AddDays(-2)
                },
                new Ticket
                {
                    Id = 5, Category = "Учётная запись", Description = "Забыл пароль от учётной записи",
                    Priority = "Средний", Status = StatusHelper.Rejected,
                    Author = "Орлов Д.Н.", CreatedDate = today.AddDays(-3)
                },
                new Ticket
                {
                    Id = 6, Category = "Оборудование", Description = "Не включается компьютер, кабинет 105",
                    Priority = "Высокий", Status = StatusHelper.InProgress,
                    Author = "Иванов И.И.", CreatedDate = today.AddDays(-1)
                },
                new Ticket
                {
                    Id = 7, Category = "Сеть", Description = "Подключить принтер к школьной сети",
                    Priority = "Низкий", Status = StatusHelper.Done,
                    Author = "Сидоров П.П.", CreatedDate = today.AddDays(-4)
                }
            };
        }

        /// <summary>
        /// Номер следующей заявки. В БД эту роль будет выполнять IDENTITY-столбец.
        /// </summary>
        public static int NextTicketId(IEnumerable<Ticket> tickets)
        {
            return tickets.Any() ? tickets.Max(t => t.Id) + 1 : 1;
        }
    }
}