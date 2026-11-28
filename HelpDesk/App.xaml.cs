using System.Windows;
using HelpDesk.Models;
using HelpDesk.Services;
using HelpDesk.Views;

namespace HelpDesk
{
    /// <summary>
    /// Точка входа приложения. Стартовое окно не задаётся в XAML (StartupUri),
    /// а выбирается кодом: сначала открывается LoginWindow,
    /// после успешного входа — MainWindow, при выходе — снова LoginWindow.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Сервисы живут столько же, сколько приложение:
        /// при выходе из системы заявки, созданные за сеанс, не теряются.
        /// </summary>
        public static AuthService Auth { get; } = new AuthService();
        public static TicketService Tickets { get; } = new TicketService();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            ShowLogin();
        }

        public static void ShowLogin()
        {
            var loginWindow = new LoginWindow();
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
        }

        public static void ShowMain(User user)
        {
            var mainWindow = new MainWindow(user);
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
        }

        public static void ExitSystem()
        {
            Current.Shutdown();
        }
    }
}