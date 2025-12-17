using System;
using System.Windows.Forms;

namespace TourAgencySystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Глобальная обработка исключений
            Application.ThreadException += (sender, e) =>
                ShowError("Неожиданная ошибка", e.Exception);

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                ShowError("Критическая ошибка", e.ExceptionObject as Exception);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Инициализация данных
                var dataManager = new DataManager();
                dataManager.InitializeSampleData();

                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                ShowError("Ошибка запуска приложения", ex);
            }
        }

        private static void ShowError(string title, Exception ex)
        {
            string message = ex?.Message ?? "Неизвестная ошибка";
            string details = ex?.ToString() ?? "Нет дополнительной информации";

            MessageBox.Show($"{title}: {message}\n\nДетали:\n{details}",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}