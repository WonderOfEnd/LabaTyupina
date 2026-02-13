using System;
using System.Windows.Forms;
using WindowsFormsApp;

namespace LabaTyupina
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Включение визуальных стилей для приложения
            Application.EnableVisualStyles();
            // Настройка совместимости с различными версиями Windows Forms
            Application.SetCompatibleTextRenderingDefault(false);
            // Запуск основной формы приложения
            Application.Run(new Form1());
        }
    }
}
