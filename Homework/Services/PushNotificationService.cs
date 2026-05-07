using Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Services
{
    /// <summary>
    /// Сервис отправки Push-уведомлений
    /// </summary>
    public class PushNotificationService : INotificationService
    {
        private readonly ILoggerService _logger;

        /// <summary>
        /// Название сервиса
        /// </summary>
        public string Name => "Push";

        public PushNotificationService(ILoggerService logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Отправляет Push-уведомление
        /// </summary>
        public void Send(string message)
        {
            _logger.LogInfo($"Push: отправка сообщения \"{message}\"");
            _logger.LogInfo("Push: сообщение успешно отправлено");
        }
    }
}
