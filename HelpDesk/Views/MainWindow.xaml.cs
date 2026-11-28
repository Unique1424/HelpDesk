using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using HelpDesk.Helpers;
using HelpDesk.Models;

namespace HelpDesk.Views
{
    /// <summary>
    /// Главное окно системы: поиск, фильтрация, таблица заявок
    /// и переходы в окна создания и редактирования.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly User currentUser;
        private bool statusFilterReady;

        public MainWindow(User user)
        {
            InitializeComponent();

            currentUser = user ?? throw new ArgumentNullException(nameof(user));

            // Верхняя панель: текущий пользователь и дата.
            UserTextBlock.Text = "Пользователь: " + currentUser.FullName;
            UserRoleTextBlock.Text = currentUser.Role;
            CurrentDateTextBlock.Text = DateTime.Today.ToString("dd.MM.yyyy, dddd");

            // Фильтр статуса: «Все» выбран по умолчанию.
            StatusComboBox.ItemsSource = StatusHelper.StatusesWithAll;
            statusFilterReady = true;
            StatusComboBox.SelectedIndex = 0;

            LoadTickets();
        }

        /// <summary>
        /// Загружает заявки с учётом строки поиска и фильтра статуса.
        /// Поиск и фильтр применяются одновременно в методе GetFiltered.
        /// </summary>
        private void LoadTickets(string infoMessage = null)
        {
            var status = StatusComboBox.SelectedItem as string ?? StatusHelper.All;
            var search = SearchTextBox.Text;

            var found = App.Tickets.GetFiltered(search, status);
            var total = App.Tickets.GetAll().Count;

            TicketsDataGrid.ItemsSource = found;
            EmptyStateTextBlock.Visibility = found.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            CountTextBlock.Text = found.Count == total
                ? $"Показано заявок: {total}"
                : $"Показано заявок: {found.Count} из {total}";

            SetStatus(infoMessage ?? DescribeFilter(search, status, found.Count));
        }

        private static string DescribeFilter(string search, string status, int found)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(search))
                parts.Add($"поиск «{search.Trim()}»");
            if (status != StatusHelper.All)
                parts.Add($"статус «{status}»");

            if (parts.Count == 0)
                return $"Загружено тестовых заявок: {found}. Подключение к MS SQL Server будет выполнено на следующем этапе.";

            return $"Условия: {string.Join(", ", parts)}. Найдено заявок: {found}.";
        }

        private void SetStatus(string message)
        {
            StatusTextBlock.Text = message;
        }

        private Ticket SelectedTicket => TicketsDataGrid.SelectedItem as Ticket;

        // ================= Добавление =================
        private void AddTicketButton_Click(object sender, RoutedEventArgs e)
        {
            var createWindow = new TicketCreateWindow(currentUser)
            {
                Owner = this
            };

            // Модальное окно: пользователь не может вернуться в главное окно,
            // пока не создаст заявку или не нажмёт «Отмена».
            if (createWindow.ShowDialog() != true || createWindow.CreatedTicket == null)
                return;

            var ticket = createWindow.CreatedTicket;
            App.Tickets.Add(ticket);

            // После добавления фильтры сбрасываются, чтобы новая заявка точно была видна.
            ResetFilters(false);
            LoadTickets($"Заявка №{ticket.Id} создана.");
        }

        // ================= Редактирование =================
        private void EditTicketButton_Click(object sender, RoutedEventArgs e)
        {
            OpenTicketEditor();
        }

        private void TicketsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedTicket != null)
                OpenTicketEditor();
        }

        private void OpenTicketEditor()
        {
            var ticket = SelectedTicket;

            // Проверка: нельзя редактировать заявку, если она не выбрана.
            if (ticket == null)
            {
                SetStatus("Сначала выберите заявку в таблице.");
                MessageBox.Show(this, "Сначала выберите заявку в таблице.", "Редактирование",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var editWindow = new TicketEditWindow(ticket) { Owner = this };

            if (editWindow.ShowDialog() != true || editWindow.EditedTicket == null)
                return;

            // Обновляем именно объект из списка, чтобы DataGrid отразил изменения.
            var target = App.Tickets.Find(ticket.Id);
            if (target != null && !ReferenceEquals(target, editWindow.EditedTicket))
            {
                target.Category = editWindow.EditedTicket.Category;
                target.Description = editWindow.EditedTicket.Description;
                target.Priority = editWindow.EditedTicket.Priority;
                target.Status = editWindow.EditedTicket.Status;
            }

            LoadTickets($"Заявка №{ticket.Id} сохранена.");

            // Возвращаем выделение на изменённую строку.
            foreach (var item in TicketsDataGrid.Items)
            {
                if (item is Ticket row && ReferenceEquals(row, target ?? ticket))
                {
                    TicketsDataGrid.SelectedItem = row;
                    TicketsDataGrid.ScrollIntoView(row);
                    break;
                }
            }
        }

        // ================= Удаление =================
        private void DeleteTicketButton_Click(object sender, RoutedEventArgs e)
        {
            var ticket = SelectedTicket;

            // Проверка: нельзя удалить заявку, если она не выбрана.
            if (ticket == null)
            {
                SetStatus("Сначала выберите заявку в таблице.");
                MessageBox.Show(this, "Сначала выберите заявку в таблице.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var answer = MessageBox.Show(this,
                $"Удалить заявку №{ticket.Id}?\n\n{ticket.Category}: {ticket.Description}",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);

            if (answer != MessageBoxResult.Yes)
            {
                SetStatus("Удаление отменено.");
                return;
            }

            // Настоящее удаление из БД пока не выполняется — данные только в памяти.
            App.Tickets.Delete(ticket);
            LoadTickets($"Заявка №{ticket.Id} удалена.");
        }

        // ================= Поиск и фильтр =================
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            LoadTickets();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Живой поиск: результат обновляется по мере ввода.
            if (IsInitialized)
                LoadTickets();
        }

        private void StatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (statusFilterReady && IsInitialized)
                LoadTickets();
        }

        private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            ResetFilters(true);
        }

        private void ResetFilters(bool showMessage)
        {
            SearchTextBox.Text = "";
            StatusComboBox.SelectedIndex = 0;
            LoadTickets(showMessage ? "Фильтры сброшены. Показаны все заявки." : null);
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            SearchTextBox.Focus();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadTickets("Список заявок обновлён.");
        }

        // ================= Выход =================
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var answer = MessageBox.Show(this,
                "Выйти из системы и вернуться к окну входа?",
                "Выход из системы",
                MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);

            if (answer != MessageBoxResult.Yes)
                return;

            App.Auth.Logout();
            App.ShowLogin();
            Close();
        }
    }
}