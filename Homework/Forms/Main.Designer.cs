namespace Homework
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            leftPanel = new Panel();
            panelPush = new Panel();
            label2 = new Label();
            labelPush = new Label();
            pictureBoxPush = new PictureBox();
            panelSMS = new Panel();
            label1 = new Label();
            labelSMS = new Label();
            pictureBoxSMS = new PictureBox();
            panelEmail = new Panel();
            labelActive = new Label();
            labelEmail = new Label();
            pictureBoxEmail = new PictureBox();
            descriptionOfApp = new Label();
            Title = new Label();
            icon = new PictureBox();
            mainPanel = new Panel();
            buttonSendMessage = new Button();
            comboBoxTypeOfNotify = new ComboBox();
            labelTypeOfNotify = new Label();
            inputMessage = new TextBox();
            labelMessage = new Label();
            labelNotify = new Label();
            labelSendNotify = new Label();
            logsText = new RichTextBox();
            logsPanel = new Panel();
            buttonDeleteLogs = new Button();
            labelLogs = new Label();
            leftPanel.SuspendLayout();
            panelPush.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPush).BeginInit();
            panelSMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxSMS).BeginInit();
            panelEmail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEmail).BeginInit();
            ((System.ComponentModel.ISupportInitialize)icon).BeginInit();
            mainPanel.SuspendLayout();
            logsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = SystemColors.InactiveBorder;
            leftPanel.Controls.Add(panelPush);
            leftPanel.Controls.Add(panelSMS);
            leftPanel.Controls.Add(panelEmail);
            leftPanel.Controls.Add(descriptionOfApp);
            leftPanel.Controls.Add(Title);
            leftPanel.Controls.Add(icon);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(239, 585);
            leftPanel.TabIndex = 0;
            // 
            // panelPush
            // 
            panelPush.BackColor = SystemColors.ButtonHighlight;
            panelPush.Controls.Add(label2);
            panelPush.Controls.Add(labelPush);
            panelPush.Controls.Add(pictureBoxPush);
            panelPush.Location = new Point(12, 367);
            panelPush.Name = "panelPush";
            panelPush.Size = new Size(212, 57);
            panelPush.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(67, 30);
            label2.Name = "label2";
            label2.Size = new Size(60, 17);
            label2.TabIndex = 4;
            label2.Text = "Активен";
            // 
            // labelPush
            // 
            labelPush.AutoSize = true;
            labelPush.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelPush.Location = new Point(66, 6);
            labelPush.Name = "labelPush";
            labelPush.Size = new Size(44, 21);
            labelPush.TabIndex = 3;
            labelPush.Text = "Push";
            // 
            // pictureBoxPush
            // 
            pictureBoxPush.Image = Properties.Resources.resized_RTU8UTAA6Z_I78R_IRNwOGHdXdZA7ztJg2kCusbY7aTNTEorfhGg1TrBCBCEhd5T7RX3mbQFzWVwPobqCQqn_GMj;
            pictureBoxPush.Location = new Point(3, 3);
            pictureBoxPush.Name = "pictureBoxPush";
            pictureBoxPush.Size = new Size(57, 54);
            pictureBoxPush.TabIndex = 2;
            pictureBoxPush.TabStop = false;
            // 
            // panelSMS
            // 
            panelSMS.BackColor = SystemColors.ButtonHighlight;
            panelSMS.Controls.Add(label1);
            panelSMS.Controls.Add(labelSMS);
            panelSMS.Controls.Add(pictureBoxSMS);
            panelSMS.Location = new Point(12, 295);
            panelSMS.Name = "panelSMS";
            panelSMS.Size = new Size(212, 57);
            panelSMS.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.DarkGreen;
            label1.Location = new Point(69, 33);
            label1.Name = "label1";
            label1.Size = new Size(60, 17);
            label1.TabIndex = 3;
            label1.Text = "Активен";
            // 
            // labelSMS
            // 
            labelSMS.AutoSize = true;
            labelSMS.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelSMS.Location = new Point(66, 8);
            labelSMS.Name = "labelSMS";
            labelSMS.Size = new Size(43, 21);
            labelSMS.TabIndex = 2;
            labelSMS.Text = "SMS";
            // 
            // pictureBoxSMS
            // 
            pictureBoxSMS.Image = Properties.Resources.resized_pcNfk6UhQ9dxPWVmiM0UeZoBGqtPpM1nLoVFIfNsbtAvKZ_EsRHeTJLx9qlFCjnx6C1kdGXsRc0BTP3sfhy80lR9;
            pictureBoxSMS.Location = new Point(3, 3);
            pictureBoxSMS.Name = "pictureBoxSMS";
            pictureBoxSMS.Size = new Size(57, 54);
            pictureBoxSMS.TabIndex = 1;
            pictureBoxSMS.TabStop = false;
            // 
            // panelEmail
            // 
            panelEmail.BackColor = SystemColors.ButtonHighlight;
            panelEmail.Controls.Add(labelActive);
            panelEmail.Controls.Add(labelEmail);
            panelEmail.Controls.Add(pictureBoxEmail);
            panelEmail.Location = new Point(12, 222);
            panelEmail.Name = "panelEmail";
            panelEmail.Size = new Size(212, 57);
            panelEmail.TabIndex = 2;
            // 
            // labelActive
            // 
            labelActive.AutoSize = true;
            labelActive.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelActive.ForeColor = Color.DarkGreen;
            labelActive.Location = new Point(67, 33);
            labelActive.Name = "labelActive";
            labelActive.Size = new Size(60, 17);
            labelActive.TabIndex = 2;
            labelActive.Text = "Активен";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelEmail.Location = new Point(66, 6);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(48, 21);
            labelEmail.TabIndex = 1;
            labelEmail.Text = "Email";
            // 
            // pictureBoxEmail
            // 
            pictureBoxEmail.Image = Properties.Resources.resized_OMVghOrqLqGBKWVUToLbwEb8DDmXHWy4gan4Jx_j1WAZPufiRGd3JfRqP9QRxb7hnN_Jeihh8s1mLgGpc9deoh5R;
            pictureBoxEmail.Location = new Point(3, 0);
            pictureBoxEmail.Name = "pictureBoxEmail";
            pictureBoxEmail.Size = new Size(57, 57);
            pictureBoxEmail.TabIndex = 0;
            pictureBoxEmail.TabStop = false;
            // 
            // descriptionOfApp
            // 
            descriptionOfApp.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            descriptionOfApp.ForeColor = SystemColors.GrayText;
            descriptionOfApp.Location = new Point(12, 146);
            descriptionOfApp.Name = "descriptionOfApp";
            descriptionOfApp.Size = new Size(189, 61);
            descriptionOfApp.TabIndex = 1;
            descriptionOfApp.Text = "Приложение для быстрой отправки уведомлений через раные каналы";
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Title.ForeColor = Color.MediumBlue;
            Title.Location = new Point(9, 102);
            Title.Name = "Title";
            Title.Size = new Size(166, 30);
            Title.TabIndex = 0;
            Title.Text = "NotificationApp";
            // 
            // icon
            // 
            icon.Image = Properties.Resources.result_4acc4896_0ee4_425f_b2c4_70ecbc87212f;
            icon.Location = new Point(12, 12);
            icon.Name = "icon";
            icon.Size = new Size(75, 75);
            icon.TabIndex = 0;
            icon.TabStop = false;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = SystemColors.ButtonHighlight;
            mainPanel.Controls.Add(buttonSendMessage);
            mainPanel.Controls.Add(comboBoxTypeOfNotify);
            mainPanel.Controls.Add(labelTypeOfNotify);
            mainPanel.Controls.Add(inputMessage);
            mainPanel.Controls.Add(labelMessage);
            mainPanel.Controls.Add(labelNotify);
            mainPanel.Controls.Add(labelSendNotify);
            mainPanel.Location = new Point(254, 12);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(534, 340);
            mainPanel.TabIndex = 1;
            // 
            // buttonSendMessage
            // 
            buttonSendMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonSendMessage.BackColor = Color.SlateBlue;
            buttonSendMessage.FlatStyle = FlatStyle.Flat;
            buttonSendMessage.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSendMessage.ForeColor = SystemColors.ButtonFace;
            buttonSendMessage.Image = Properties.Resources.iconSendM;
            buttonSendMessage.ImageAlign = ContentAlignment.MiddleRight;
            buttonSendMessage.Location = new Point(19, 275);
            buttonSendMessage.Name = "buttonSendMessage";
            buttonSendMessage.Size = new Size(490, 40);
            buttonSendMessage.TabIndex = 7;
            buttonSendMessage.Text = "Отправить уведомление";
            buttonSendMessage.UseVisualStyleBackColor = false;
            // 
            // comboBoxTypeOfNotify
            // 
            comboBoxTypeOfNotify.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxTypeOfNotify.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTypeOfNotify.Font = new Font("Segoe UI", 12F);
            comboBoxTypeOfNotify.FormattingEnabled = true;
            comboBoxTypeOfNotify.Location = new Point(21, 236);
            comboBoxTypeOfNotify.Name = "comboBoxTypeOfNotify";
            comboBoxTypeOfNotify.Size = new Size(488, 29);
            comboBoxTypeOfNotify.TabIndex = 6;
            // 
            // labelTypeOfNotify
            // 
            labelTypeOfNotify.AutoSize = true;
            labelTypeOfNotify.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTypeOfNotify.Location = new Point(19, 210);
            labelTypeOfNotify.Name = "labelTypeOfNotify";
            labelTypeOfNotify.Size = new Size(144, 21);
            labelTypeOfNotify.TabIndex = 5;
            labelTypeOfNotify.Text = "Тип уведомления";
            // 
            // inputMessage
            // 
            inputMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            inputMessage.Font = new Font("Segoe UI", 12F);
            inputMessage.Location = new Point(19, 117);
            inputMessage.MinimumSize = new Size(0, 75);
            inputMessage.Name = "inputMessage";
            inputMessage.PlaceholderText = "Введите текст уведомления...";
            inputMessage.Size = new Size(490, 75);
            inputMessage.TabIndex = 4;
            // 
            // labelMessage
            // 
            labelMessage.AutoSize = true;
            labelMessage.BackColor = SystemColors.ButtonHighlight;
            labelMessage.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelMessage.Location = new Point(17, 90);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(100, 21);
            labelMessage.TabIndex = 3;
            labelMessage.Text = "Сообщение";
            // 
            // labelNotify
            // 
            labelNotify.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelNotify.ForeColor = SystemColors.GrayText;
            labelNotify.Location = new Point(17, 49);
            labelNotify.Name = "labelNotify";
            labelNotify.Size = new Size(298, 28);
            labelNotify.TabIndex = 2;
            labelNotify.Text = "Выберите канал и отправьте сообщение";
            // 
            // labelSendNotify
            // 
            labelSendNotify.AutoSize = true;
            labelSendNotify.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelSendNotify.Location = new Point(10, 5);
            labelSendNotify.Name = "labelSendNotify";
            labelSendNotify.Size = new Size(317, 37);
            labelSendNotify.TabIndex = 0;
            labelSendNotify.Text = "Отправка уведомлений";
            // 
            // logsText
            // 
            logsText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            logsText.BorderStyle = BorderStyle.FixedSingle;
            logsText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            logsText.Location = new Point(17, 42);
            logsText.Name = "logsText";
            logsText.Size = new Size(495, 166);
            logsText.TabIndex = 2;
            logsText.Text = "";
            // 
            // logsPanel
            // 
            logsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            logsPanel.BackColor = SystemColors.ButtonHighlight;
            logsPanel.Controls.Add(buttonDeleteLogs);
            logsPanel.Controls.Add(labelLogs);
            logsPanel.Controls.Add(logsText);
            logsPanel.Location = new Point(254, 358);
            logsPanel.Name = "logsPanel";
            logsPanel.Size = new Size(534, 215);
            logsPanel.TabIndex = 3;
            // 
            // buttonDeleteLogs
            // 
            buttonDeleteLogs.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDeleteLogs.BackColor = Color.White;
            buttonDeleteLogs.FlatAppearance.BorderSize = 0;
            buttonDeleteLogs.FlatStyle = FlatStyle.Flat;
            buttonDeleteLogs.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDeleteLogs.ForeColor = Color.MediumBlue;
            buttonDeleteLogs.Image = Properties.Resources.delete;
            buttonDeleteLogs.ImageAlign = ContentAlignment.MiddleLeft;
            buttonDeleteLogs.Location = new Point(374, 9);
            buttonDeleteLogs.Name = "buttonDeleteLogs";
            buttonDeleteLogs.Size = new Size(138, 27);
            buttonDeleteLogs.TabIndex = 2;
            buttonDeleteLogs.Text = "Очистить логи";
            buttonDeleteLogs.TextAlign = ContentAlignment.MiddleRight;
            buttonDeleteLogs.UseVisualStyleBackColor = false;
            // 
            // labelLogs
            // 
            labelLogs.AutoSize = true;
            labelLogs.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelLogs.Location = new Point(17, 9);
            labelLogs.Name = "labelLogs";
            labelLogs.Size = new Size(211, 21);
            labelLogs.TabIndex = 8;
            labelLogs.Text = "Логи в реальном времени";
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(800, 585);
            Controls.Add(logsPanel);
            Controls.Add(mainPanel);
            Controls.Add(leftPanel);
            Name = "Main";
            Text = "Main";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            panelPush.ResumeLayout(false);
            panelPush.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPush).EndInit();
            panelSMS.ResumeLayout(false);
            panelSMS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxSMS).EndInit();
            panelEmail.ResumeLayout(false);
            panelEmail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEmail).EndInit();
            ((System.ComponentModel.ISupportInitialize)icon).EndInit();
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            logsPanel.ResumeLayout(false);
            logsPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel leftPanel;
        private PictureBox icon;
        private Panel mainPanel;
        private Label Title;
        private Label descriptionOfApp;
        private Label labelSendNotify;
        private Label labelNotify;
        private TextBox inputMessage;
        private Label labelMessage;
        private Label labelTypeOfNotify;
        private ComboBox comboBoxTypeOfNotify;
        private Button buttonSendMessage;
        private RichTextBox logsText;
        private Panel logsPanel;
        private Label labelLogs;
        private Button buttonDeleteLogs;
        private Panel panelEmail;
        private Panel panelPush;
        private Panel panelSMS;
        private PictureBox pictureBoxEmail;
        private PictureBox pictureBoxSMS;
        private PictureBox pictureBoxPush;
        private Label labelSMS;
        private Label labelEmail;
        private Label labelPush;
        private Label labelActive;
        private Label label2;
        private Label label1;
    }
}
