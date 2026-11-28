using System;
using System.Collections.Generic;
using System.Linq;
using HelpDesk.Data;
using HelpDesk.Models;

namespace HelpDesk.Services
{
    /// <summary>
    /// Работа с заявками.
    /// Сейчас данные хранятся в памяти (List&lt;Ticket&gt;), после подключения МS SQL Server
    /// методы GetFiltered, Add, Delete, Save будут выполнять SQL-запросы через ADO.NET.
    /// </summary>
    public class TicketService
    {
        private readonly List<Ticket> tickets;

        public TicketService()
        {
            tickets = TestData.CreateTickets();
        }

        public List<Ticket> GetAll()
        {
            return tickets;
        }

        /// <summary>
        /// Поиск по описанию, категории и статусу (без учёта регистра)
        /// с одновременной фильтрацией по статусу.
        /// </summary>
        public List<Ticket> GetFiltered(string searchText, string status)
        {
            IEnumerable<Ticket> query = tickets;

            var search = (searchText ?? "").Trim();

            if (search.Length > 0)
            {
                query = query.Where(t =>
                    (t.Description ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (t.Category ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (t.Status ?? "").IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrEmpty(status) && status != Helpers.StatusHelper.All)
                query = query.Where(t => t.Status == status);

            return query.OrderBy(t => t.Id).ToList();
        }

        public Ticket Add(Ticket ticket)
        {
            ticket.Id = TestData.NextTicketId(tickets);
            ticket.CreatedDate = DateTime.Today;
            tickets.Add(ticket);
            return ticket;
        }

        public bool Update(Ticket ticket)
        {
            var existing = tickets.FirstOrDefault(t => t.Id == ticket.Id);
            if (existing == null)
                return false;

            existing.Category = ticket.Category;
            existing.Description = ticket.Description;
            existing.Priority = ticket.Priority;
            existing.Status = ticket.Status;
            return true;
        }

        public bool Delete(Ticket ticket)
        {
            return tickets.Remove(ticket);
        }

        public Ticket Find(int id)
        {
            return tickets.FirstOrDefault(t => t.Id == id);
        }
    }
}