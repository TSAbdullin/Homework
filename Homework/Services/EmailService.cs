using Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Services
{
    /// <summary>
    /// Сервис отправки Email-уведомлений
    /// </summary>
    public class EmailService : INotificationService
    {
        private readonly ILoggerService _logger;

        /// <summary>
        /// Название сервиса
        /// </summary>
        public string Name => "Email";

        public EmailService(ILoggerService logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Отправляет Email-уведомление
        /// </summary>
        public void Send(string message)
        {
            _logger.LogInfo($"Email: отправка сообщения \"{message}\"");
            _logger.LogInfo("Email: сообщение успешно отправлено");
        }
    }
}
