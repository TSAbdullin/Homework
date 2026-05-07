using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса уведомлений
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Название сервиса
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Отправка уведомления
        /// </summary>
        void Send(string message);
    }
}
