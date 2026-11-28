using System.Windows;
using HelpDesk.Helpers;
using HelpDesk.Models;

namespace HelpDesk.Views
{
    /// <summary>
    /// Окно создания заявки. Открывается модально из MainWindow.
    /// </summary>
    public partial class TicketCreateWindow : Window
    {
        private readonly User currentUser;

        public TicketCreateWindow(User user)
        {
            InitializeComponent();

            currentUser = user;
            AuthorTextBlock.Text = user?.FullName ?? "Неизвестный пользователь";

            CategoryComboBox.ItemsSource = StatusHelper.Categories;
            CategoryComboBox.SelectedIndex = 0;

            PriorityComboBox.ItemsSource = StatusHelper.Priorities;
            PriorityComboBox.SelectedItem = "Средний";

            Loaded += (s, e) => CategoryComboBox.Focus();
        }

        /// <summary>
        /// Созданная заявка. Null, если пользователь нажал «Отмена».
        /// </summary>
        public Ticket CreatedTicket { get; private set; }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var description = (DescriptionTextBox.Text ?? "").Trim();

            // Проверки: обязательные поля и минимальная длина описания.
            if (CategoryComboBox.SelectedItem == null)
            {
                ShowError("Выберите категорию заявки.");
                CategoryComboBox.Focus();
                return;
            }

            if (PriorityComboBox.SelectedItem == null)
            {
                ShowError("Выберите приоритет заявки.");
                PriorityComboBox.Focus();
                return;
            }

            if (description.Length == 0)
            {
                ShowError("Описание не может быть пустым: опишите проблему.");
                DescriptionTextBox.Focus();
                return;
            }

            if (description.Length < 10)
            {
                ShowError("Описание слишком короткое: добавьте хотя бы 10 символов.");
                DescriptionTextBox.Focus();
                return;
            }

            CreatedTicket = new Ticket
            {
                Category = (string)CategoryComboBox.SelectedItem,
                Priority = (string)PriorityComboBox.SelectedItem,
                Description = description,
                Status = StatusHelper.New,
                Author = AuthorTextBlock.Text
            };

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CreatedTicket = null;
            DialogResult = false;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
        }
    }
}