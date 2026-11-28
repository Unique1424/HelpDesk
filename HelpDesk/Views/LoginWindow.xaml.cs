using System.Windows;
using System.Windows.Input;

namespace HelpDesk.Views
{
    /// <summary>
    /// Окно авторизации. Без успешного входа главное окно не открывается.
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => LoginTextBox.Focus();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text.Trim();
            var password = PasswordPasswordBox.Password;

            // Проверка пустых полей: сообщения разные, чтобы пользователь понимал,
            // что именно не заполнено.
            if (string.IsNullOrWhiteSpace(login) && string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите логин и пароль.");
                LoginTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(login))
            {
                ShowError("Введите логин.");
                LoginTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите пароль.");
                PasswordPasswordBox.Focus();
                return;
            }

            // Временная проверка логина и пароля (в дальнейшем — запрос к таблице Users).
            if (!App.Auth.Login(login, password))
            {
                ShowError("Неверный логин или пароль. Проверьте раскладку клавиатуры.");
                PasswordPasswordBox.Clear();
                PasswordPasswordBox.Focus();
                return;
            }

            ErrorTextBlock.Text = "";
            App.ShowMain(App.Auth.CurrentUser);
            Close();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
        }

        /// <summary>
        /// Enter на экране входа работает так же, как кнопка «Войти».
        /// </summary>
        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);

            if (e.Key == Key.Enter && !LoginButton.IsKeyboardFocused)
                LoginButton_Click(LoginButton, new RoutedEventArgs());
        }
    }
}