using System.Windows;
using HelpDesk.Helpers;
using HelpDesk.Models;

namespace HelpDesk.Views
{
    /// <summary>
    /// Окно редактирования выбранной заявки.
    /// Редактируется копия: если пользователь нажмёт «Отмена»,
    /// исходная заявка останется без изменений.
    /// </summary>
    public partial class TicketEditWindow : Window
    {
        private readonly Ticket source;
        private readonly Ticket draft;

        public TicketEditWindow(Ticket ticket)
        {
            InitializeComponent();

            source = ticket ?? throw new System.ArgumentNullException(nameof(ticket));
            draft = ticket.Clone();

            TitleTextBlock.Text = $"Редактирование заявки №{ticket.Id}";
            SubtitleTextBlock.Text = "Измените нужные поля и нажмите «Сохранить изменения».";
            TicketNumberTextBlock.Text = ticket.Id.ToString();
            AuthorTextBlock.Text = ticket.Author;
            CreatedDateTextBlock.Text = ticket.CreatedDate.ToString("dd.MM.yyyy");

            CategoryComboBox.ItemsSource = StatusHelper.Categories;
            PriorityComboBox.ItemsSource = StatusHelper.Priorities;
            StatusComboBox.ItemsSource = StatusHelper.Statuses;

            CategoryComboBox.SelectedItem = ticket.Category;
            PriorityComboBox.SelectedItem = ticket.Priority;
            StatusComboBox.SelectedItem = ticket.Status;

            // Если в заявке значение, которого нет в списке, — оно остаётся в поле.
            if (CategoryComboBox.SelectedItem == null)
                CategoryComboBox.Text = ticket.Category;

            DescriptionTextBox.Text = ticket.Description;
        }

        /// <summary>
        /// Изменённая заявка. Null, если пользователь нажал «Отмена».
        /// </summary>
        public Ticket EditedTicket { get; private set; }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var description = (DescriptionTextBox.Text ?? "").Trim();

            if (CategoryComboBox.SelectedItem == null)
            {
                ShowError("Выберите категорию заявки.");
                return;
            }

            if (PriorityComboBox.SelectedItem == null)
            {
                ShowError("Выберите приоритет заявки.");
                return;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                ShowError("Выберите статус заявки.");
                return;
            }

            if (description.Length == 0)
            {
                ShowError("Описание не может быть пустым.");
                DescriptionTextBox.Focus();
                return;
            }

            if (description.Length < 10)
            {
                ShowError("Описание слишком короткое: добавьте хотя бы 10 символов.");
                DescriptionTextBox.Focus();
                return;
            }

            draft.Category = (string)CategoryComboBox.SelectedItem;
            draft.Priority = (string)PriorityComboBox.SelectedItem;
            draft.Status = (string)StatusComboBox.SelectedItem;
            draft.Description = description;

            EditedTicket = draft;
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            EditedTicket = null;
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
        }
    }
}