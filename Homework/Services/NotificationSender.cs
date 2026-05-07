using Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Services
{
    /// <summary>
    /// Запускает отправку уведомления через выбранный сервис
    /// </summary>
    public class NotificationSender
    {
        private readonly INotificationService _notificationService;

        public NotificationSender(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        /// <summary>
        /// Отправляет сообщение
        /// </summary>
        public void Send(string message)
        {
            _notificationService.Send(message);
        }
    }
}
