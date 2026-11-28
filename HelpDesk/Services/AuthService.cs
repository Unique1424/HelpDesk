using System;
using HelpDesk.Data;
using HelpDesk.Models;

namespace HelpDesk.Services
{
    /// <summary>
    /// Авторизация в HelpDesk.
    /// Проверка временная (данные хранятся в памяти), после подключения MS SQL Server
    /// логин и пароль будут проверяться по таблице Users базы данных.
    /// </summary>
    public class AuthService
    {
        // Временные данные, как указано в задании: admin / admin
        private const string TempLogin = "admin";
        private const string TempPassword = "admin";

        public User CurrentUser { get; private set; }

        public bool Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return false;

            if (!string.Equals(login.Trim(), TempLogin, StringComparison.OrdinalIgnoreCase))
                return false;

            if (password != TempPassword)
                return false;

            CurrentUser = TestData.CreateAdmin();
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}