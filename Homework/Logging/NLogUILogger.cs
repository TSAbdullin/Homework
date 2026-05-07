using Homework.Interfaces;
using NLog;
using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Logging
{
    public class NLogUILogger : ILoggerService
    {
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

        private RichTextBox _logsBox;

        /// <summary>
        /// Подключает RichTextBox для отображения логов
        /// </summary>
        public void SetLogsBox(RichTextBox logsBox)
        {
            _logsBox = logsBox;
        }

        /// <summary>
        /// Записывает информационный лог
        /// </summary>
        public void LogInfo(string message)
        {
            _logger.Info(message);

            AddToUi("INFO", message);
        }

        /// <summary>
        /// Записывает лог ошибки
        /// </summary>
        public void LogError(string message)
        {
            _logger.Error(message);

            AddToUi("ERROR", message);
        }

        /// <summary>
        /// Записывает лог ошибки с исключением
        /// </summary>
        public void LogError(string message, Exception exception)
        {
            _logger.Error(exception, message);

            AddToUi("ERROR", $"{message}: {exception.Message}");
        }

        /// <summary>
        /// Добавляет запись в RichTextBox
        /// </summary>
        private void AddToUi(string type, string message)
        {
            if (_logsBox is null)
            {
                return;
            }

            string log = $"[{DateTime.Now}] [{type}] {message}";

            if (_logsBox.InvokeRequired)
            {
                _logsBox.Invoke(new Action(() =>
                {
                    _logsBox.AppendText(log + Environment.NewLine);
                }));

                return;
            }

            _logsBox.AppendText(log + Environment.NewLine);
        }
    }
}