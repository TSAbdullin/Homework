using Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Services
{
    /// <summary>
    /// Сервис отправки SMS-уведомлений
    /// </summary>
    public class SmsService : INotificationService
    {
        private readonly ILoggerService _logger;

        /// <summary>
        /// Название сервиса
        /// </summary>
        public string Name => "SMS";

        public SmsService(ILoggerService logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Отправляет SMS-уведомление
        /// </summary>
        public void Send(string message)
        {
            _logger.LogInfo($"SMS: отправка сообщения \"{message}\"");
            _logger.LogInfo("SMS: сообщение успешно отправлено");
        }
    }
}
