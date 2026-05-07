using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Interfaces
{
    /// <summary>
    /// Интерфейс логгера
    /// </summary>
    public interface ILoggerService
    {
        /// <summary>
        /// Записывает информационное сообщение
        /// </summary>
        void LogInfo(string message);

        /// <summary>
        /// Записывает ошибку
        /// </summary>
        void LogError(string message);

        /// <summary>
        /// Записывает ошибку с исключением
        /// </summary>
        void LogError(string message, Exception exception);

        /// <summary>
        /// Подключает RichTextBox для вывода логов на форме
        /// </summary>
        void SetLogsBox(RichTextBox logsBox);
    }
}
