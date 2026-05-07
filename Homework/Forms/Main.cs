using Homework.Interfaces;
using Homework.Services;
using NLog;
using System.Diagnostics;

namespace Homework
{
    /// <summary>
    /// Главная форма приложения
    /// </summary>
    public partial class Main : Form
    {
        private readonly List<INotificationService> _services;

        private readonly ILoggerService _logger;

        /// <summary>
        /// Создает главную форму
        /// </summary>
        public Main(IEnumerable<INotificationService> services, ILoggerService logger)
        {
            InitializeComponent();

            _services = services.ToList();
            _logger = logger;

            _logger.SetLogsBox(logsText);

            LoadServices();
            AddEvents();

            _logger.LogInfo("Главная форма загружена");
        }

        /// <summary>
        /// Загружает сервисы уведомлений в ComboBox
        /// </summary>
        private void LoadServices()
        {
            comboBoxTypeOfNotify.DataSource = _services;
            comboBoxTypeOfNotify.DisplayMember = "Name";

            if (comboBoxTypeOfNotify.Items.Count > 0)
            {
                comboBoxTypeOfNotify.SelectedIndex = 0;
            }

            _logger.LogInfo("Сервисы уведомлений загружены");
        }

        /// <summary>
        /// Подключает события элементов формы
        /// </summary>
        private void AddEvents()
        {
            buttonSendMessage.Click += buttonSendMessage_Click;
            buttonDeleteLogs.Click += buttonDeleteLogs_Click;

            panelEmail.Click += panelEmail_Click;
            panelSMS.Click += panelSMS_Click;
            panelPush.Click += panelPush_Click;

            pictureBoxEmail.Click += panelEmail_Click;
            pictureBoxSMS.Click += panelSMS_Click;
            pictureBoxPush.Click += panelPush_Click;
        }

        /// <summary>
        /// Отправляет уведомление
        /// </summary>
        private void buttonSendMessage_Click(object sender, EventArgs e)
        {
            string message = inputMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(message))
            {
                _logger.LogError("Попытка отправить пустое сообщение");

                MessageBox.Show(
                    "Введите сообщение перед отправкой.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (IsDetroitEasterEgg(message))
            {
                StartDetroitEasterEgg();

                return;
            }

            if (IsLegendEasterEgg(message))
            {
                StartLegendEasterEgg();

                return;
            }

            INotificationService selectedService =
                comboBoxTypeOfNotify.SelectedItem as INotificationService;

            if (selectedService is null)
            {
                _logger.LogError("Сервис уведомлений не выбран");

                MessageBox.Show(
                    "Выберите тип уведомления.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                _logger.LogInfo($"Выбран сервис: {selectedService.Name}");
                _logger.LogInfo($"Начата отправка уведомления. Сообщение: \"{message}\"");

                NotificationSender senderService = new NotificationSender(selectedService);

                senderService.Send(message);

                MessageBox.Show(
                    "Уведомление успешно отправлено.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError("Ошибка при отправке уведомления", ex);

                MessageBox.Show(
                    $"Не удалось отправить уведомление.\n\nПричина: {ex.Message}",
                    "Ошибка отправки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Проверяет секретную фразу Detroit Become Human
        /// </summary>
        private bool IsDetroitEasterEgg(string message)
        {
            string lowerMessage = message.ToLower();

            return lowerMessage.Contains("28 ударов ножом")
                || lowerMessage.Contains("28 stab wounds");
        }

        private void StartLegendEasterEgg()
        {
            _logger.LogInfo("[ПАСХАЛКА] Активирована секретная фраза про легенд");

            MessageBox.Show(
                "ОЛЯ И ДАРИНА — ЛЕГЕНДЫ \n\nNotificationApp и председатель антикора Тимур официально это подтверждают!",
                "TOP SECRET пасхалка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Проверяет секретную фразу про легенд
        /// </summary>
        private bool IsLegendEasterEgg(string message)
        {
            string lowerMessage = message.ToLower();

            return lowerMessage.Contains("оля и дарина легенды")
                || lowerMessage.Contains("дарина и оля легенды")
                || lowerMessage.Contains("оля легенда")
                || lowerMessage.Contains("дарина легенда");
        }

        /// <summary>
        /// Запускает пасхалку Detroit Become Human
        /// </summary>
        private void StartDetroitEasterEgg()
        {
            try
            {
                _logger.LogInfo("[ПАСХАЛКА] Активирована секретная фраза Detroit Become Human");

                string videoPath = Path.Combine(Application.StartupPath, "Files/detroit.mp4");

                if (!File.Exists(videoPath))
                {
                    throw new FileNotFoundException("Файл detroit.mp4 не найден");
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = videoPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Ошибка запуска пасхалки", ex);

                MessageBox.Show(
                    $"Не удалось открыть видео.\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Очищает логи на форме
        /// </summary>
        private void buttonDeleteLogs_Click(object sender, EventArgs e)
        {
            logsText.Clear();

            try
            {
                LogManager.Flush();

                string logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

                string allLogsPath = Path.Combine(logsDirectory, "all.log");
                string errorLogsPath = Path.Combine(logsDirectory, "errors.log");

                if (File.Exists(allLogsPath))
                {
                    File.WriteAllText(allLogsPath, string.Empty);
                }

                if (File.Exists(errorLogsPath))
                {
                    File.WriteAllText(errorLogsPath, string.Empty);
                }

                _logger.LogInfo("Логи очищены");
            }
            catch (Exception ex)
            {
                _logger.LogError("Не удалось очистить файл логов", ex);
            }
        }

        /// <summary>
        /// Выбирает Email через карточку
        /// </summary>
        private void panelEmail_Click(object sender, EventArgs e)
        {
            SelectServiceByName("Email");
        }

        /// <summary>
        /// Выбирает SMS через карточку
        /// </summary>
        private void panelSMS_Click(object sender, EventArgs e)
        {
            SelectServiceByName("SMS");
        }

        /// <summary>
        /// Выбирает Push через карточку
        /// </summary>
        private void panelPush_Click(object sender, EventArgs e)
        {
            SelectServiceByName("Push");
        }

        /// <summary>
        /// Выбирает сервис по имени
        /// </summary>
        private void SelectServiceByName(string name)
        {
            for (int i = 0; i < comboBoxTypeOfNotify.Items.Count; i++)
            {
                INotificationService service =
                    comboBoxTypeOfNotify.Items[i] as INotificationService;

                if (service is not null && service.Name == name)
                {
                    comboBoxTypeOfNotify.SelectedIndex = i;

                    _logger.LogInfo($"Пользователь выбрал сервис через карточку: {name}");

                    return;
                }
            }
        }
    }
}
