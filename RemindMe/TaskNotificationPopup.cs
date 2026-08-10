using System;
using System.Drawing;
using System.Windows.Forms;
using Database.Entity;

namespace RemindMe
{
    /// <summary>
    /// Bottom-Right Corner Notification Popup for Active Task
    /// Shows every 1 minute with current active task
    /// </summary>
    public partial class TaskNotificationPopup : Form
    {
        private TaskEntity _currentTask;
        private int _completedCount;
        private int _totalCount;
        private const int PopupWidth = 350;
        private const int PopupHeight = 150;
        private const int ScreenMargin = 10;

        public TaskNotificationPopup()
        {
            InitializeComponent();
            ConfigureForm();
        }

        public TaskNotificationPopup(TaskEntity activeTask, int completedCount, int totalCount)
            : this()
        {
            _currentTask = activeTask;
            _completedCount = completedCount;
            _totalCount = totalCount;
            UpdateTaskDisplay();
        }

        private void ConfigureForm()
        {
            // Form Settings
            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.Size = new Size(PopupWidth, PopupHeight);
            this.BackColor = Color.FromArgb(33, 150, 243); // Material Blue
            this.ForeColor = Color.White;
            this.Opacity = 0.95;

            // Position at bottom-right corner
            PositionAtBottomRight();

            // Create Controls
            CreateControls();
        }

        private void CreateControls()
        {
            // Close Button
            Button btnClose = new Button
            {
                Text = "✕",
                Size = new Size(30, 30),
                Location = new Point(PopupWidth - 40, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(21, 128, 230),
                ForeColor = Color.White,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            // Title Label
            Label lblTitle = new Label
            {
                Text = "📋 Active Task",
                Location = new Point(15, 10),
                Size = new Size(PopupWidth - 60, 25),
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblTitle);

            // Task Name Label
            Label lblTaskName = new Label
            {
                Text = "Loading...",
                Location = new Point(15, 40),
                Size = new Size(PopupWidth - 30, 30),
                Font = new Font("Arial", 10, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = false,
                WordWrap = true
            };
            lblTaskName.Name = "lblTaskName";
            this.Controls.Add(lblTaskName);

            // Progress Label
            Label lblProgress = new Label
            {
                Text = "Progress: 0/0",
                Location = new Point(15, 75),
                Size = new Size(PopupWidth - 30, 20),
                Font = new Font("Arial", 9),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            lblProgress.Name = "lblProgress";
            this.Controls.Add(lblProgress);

            // Time Label
            Label lblTime = new Label
            {
                Text = DateTime.Now.ToString("HH:mm:ss"),
                Location = new Point(15, 100),
                Size = new Size(PopupWidth - 30, 20),
                Font = new Font("Arial", 8),
                ForeColor = Color.FromArgb(200, 200, 200),
                BackColor = Color.Transparent
            };
            lblTime.Name = "lblTime";
            this.Controls.Add(lblTime);

            // Update time every second
            Timer timer = new Timer { Interval = 1000 };
            timer.Tick += (s, e) => lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
            timer.Start();
        }

        public void UpdateTaskDisplay()
        {
            if (_currentTask == null)
            {
                this.Controls["lblTaskName"].Text = "🎉 No Active Task!";
                this.Controls["lblProgress"].Text = "All tasks completed!";
                this.BackColor = Color.FromArgb(76, 175, 80); // Green
                return;
            }

            this.Controls["lblTaskName"].Text = $"📌 {_currentTask.TaskName}";
            this.Controls["lblProgress"].Text = $"Progress: {_completedCount}/{_totalCount}";
        }

        public void ShowChampionNotification()
        {
            this.BackColor = Color.FromArgb(255, 193, 7); // Golden Yellow
            this.Controls["lblTaskName"].Text = "🏆 CHAMPION!";
            this.Controls["lblProgress"].Text = "All tasks completed!";
            this.Size = new Size(PopupWidth, 180);
            
            Label lblCompletedTime = new Label
            {
                Text = $"Completed: {DateTime.Now:dd/MM/yyyy HH:mm:ss}",
                Location = new Point(15, 100),
                Size = new Size(PopupWidth - 30, 40),
                Font = new Font("Arial", 9),
                ForeColor = Color.FromArgb(51, 51, 51),
                BackColor = Color.Transparent,
                WordWrap = true
            };
            this.Controls.Add(lblCompletedTime);

            PositionAtBottomRight();
        }

        private void PositionAtBottomRight()
        {
            int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;

            this.Left = screenWidth - this.Width - ScreenMargin;
            this.Top = screenHeight - this.Height - ScreenMargin;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(PopupWidth, PopupHeight);
            this.Name = "TaskNotificationPopup";
            this.Text = "Task Notification";
            this.ResumeLayout(false);
        }
    }
}