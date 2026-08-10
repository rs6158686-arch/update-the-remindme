using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Business_Logic_Layer;
using Database.Entity;

namespace RemindMe
{
    /// <summary>
    /// Main Task Manager Form
    /// Display daily task list with checkboxes and manage task completion
    /// </summary>
    public partial class TaskManagerForm : Form
    {
        private TaskManager _taskManager;
        private Timer _notificationTimer;
        private Timer _uiUpdateTimer;
        private TaskNotificationPopup _currentPopup;
        private Dictionary<int, CheckBox> _taskCheckboxes;
        private bool _isChampion = false;

        public TaskManagerForm()
        {
            InitializeComponent();
            InitializeTaskManager();
            InitializeTimers();
            _taskCheckboxes = new Dictionary<int, CheckBox>();
        }

        private void InitializeTaskManager()
        {
            _taskManager = new TaskManager();
            _taskManager.TaskStatusChanged += OnTaskStatusChanged;
            _taskManager.AllTasksCompleted += OnAllTasksCompleted;
            _taskManager.TaskProgress += OnTaskProgress;
        }

        private void InitializeTimers()
        {
            // Notification popup timer - every 1 minute
            _notificationTimer = new Timer { Interval = 60000 }; // 1 minute = 60000 ms
            _notificationTimer.Tick += OnNotificationTimerTick;
            _notificationTimer.Start();

            // UI update timer - every 5 seconds
            _uiUpdateTimer = new Timer { Interval = 5000 };
            _uiUpdateTimer.Tick += OnUIUpdateTimerTick;
            _uiUpdateTimer.Start();
        }

        private void OnNotificationTimerTick(object sender, EventArgs e)
        {
            if (_isChampion) return;

            // Close previous popup if exists
            _currentPopup?.Close();

            var activeTask = _taskManager.GetActiveTask();
            var completedCount = _taskManager.GetTodaysTasks().Count(t => t.IsCompleted);
            var totalCount = _taskManager.GetTodaysTasks().Count;

            if (activeTask != null)
            {
                _currentPopup = new TaskNotificationPopup(activeTask, completedCount, totalCount);
                _currentPopup.Show();
            }
        }

        private void OnUIUpdateTimerTick(object sender, EventArgs e)
        {
            RefreshTaskListUI();
        }

        private void OnTaskStatusChanged(object sender, TaskStatusChangedEventArgs e)
        {
            InvokeIfRequired(() =>
            {
                if (_taskCheckboxes.TryGetValue(e.TaskId, out var checkbox))
                {
                    checkbox.Checked = true;
                    checkbox.Enabled = true;
                }
            });
        }

        private void OnTaskProgress(object sender, TaskProgressEventArgs e)
        {
            InvokeIfRequired(() =>
            {
                UpdateProgressBar();
                RefreshTaskListUI();
            });
        }

        private void OnAllTasksCompleted(object sender, AllTasksCompletedEventArgs e)
        {
            InvokeIfRequired(() =>
            {
                _isChampion = true;
                
                // Show champion popup
                _currentPopup?.Close();
                _currentPopup = new TaskNotificationPopup();
                _currentPopup.ShowChampionNotification();
                _currentPopup.Show();

                // Update UI
                ShowChampionBadge();
                UpdateProgressBar();
                RefreshTaskListUI();

                // Stop notification timer
                _notificationTimer.Stop();
            });
        }

        private void RefreshTaskListUI()
        {
            var tasks = _taskManager.GetTodaysTasks();
            
            // Ensure all tasks have checkboxes
            foreach (var task in tasks)
            {
                if (!_taskCheckboxes.ContainsKey(task.TaskId))
                {
                    AddTaskCheckbox(task);
                }
                else
                {
                    // Update checkbox state
                    _taskCheckboxes[task.TaskId].Checked = task.IsCompleted;
                }
            }
        }

        private void AddTaskCheckbox(TaskEntity task)
        {
            var checkbox = new CheckBox
            {
                Text = task.TaskName,
                Checked = task.IsCompleted,
                AutoSize = true,
                Font = new Font("Arial", 10)
            };

            checkbox.CheckedChanged += (s, e) =>
            {
                if (checkbox.Checked && !task.IsCompleted)
                {
                    _taskManager.CompleteTask(task.TaskId);
                }
            };

            pnlTaskList.Controls.Add(checkbox);
            _taskCheckboxes[task.TaskId] = checkbox;
        }

        private void UpdateProgressBar()
        {
            double progress = _taskManager.GetProgressPercentage();
            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke(new Action(() => progressBar.Value = (int)progress));
            }
            else
            {
                progressBar.Value = (int)progress;
            }
        }

        private void ShowChampionBadge()
        {
            lblChampion.Visible = true;
            lblChampion.Text = $"🏆 CHAMPION - {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
            lblChampion.ForeColor = Color.Gold;
            lblChampion.Font = new Font("Arial", 12, FontStyle.Bold);
        }

        private void InvokeIfRequired(Action action)
        {
            if (InvokeRequired)
            {
                Invoke(action);
            }
            else
            {
                action();
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 500);
            this.Name = "TaskManagerForm";
            this.Text = "📋 Daily Task Manager";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += (s, e) =>
            {
                _notificationTimer?.Stop();
                _uiUpdateTimer?.Stop();
                _currentPopup?.Close();
            };

            // Panel for Tasks
            pnlTaskList = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(560, 300),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlTaskList);

            // Button Panel
            Panel pnlButtons = new Panel
            {
                Location = new Point(20, 390),
                Size = new Size(560, 60),
                Dock = DockStyle.Bottom
            };

            // Add Task Button
            Button btnAddTask = new Button
            {
                Text = "➕ Add Task",
                Size = new Size(150, 40),
                Location = new Point(10, 10),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnAddTask.Click += BtnAddTask_Click;
            pnlButtons.Controls.Add(btnAddTask);

            // Clear All Button
            Button btnClearAll = new Button
            {
                Text = "🗑️ Clear All",
                Size = new Size(150, 40),
                Location = new Point(170, 10),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnClearAll.Click += (s, e) =>
            {
                _taskManager.ClearTodaysTasks();
                _taskCheckboxes.Clear();
                pnlTaskList.Controls.Clear();
                _isChampion = false;
                lblChampion.Visible = false;
                progressBar.Value = 0;
                _notificationTimer.Start();
            };
            pnlButtons.Controls.Add(btnClearAll);

            this.Controls.Add(pnlButtons);

            // Progress Bar
            progressBar = new ProgressBar
            {
                Location = new Point(20, 50),
                Size = new Size(560, 25),
                Value = 0
            };
            this.Controls.Add(progressBar);

            // Champion Label
            lblChampion = new Label
            {
                Text = "🏆 CHAMPION",
                Location = new Point(20, 15),
                Size = new Size(560, 30),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Gold,
                Visible = false
            };
            this.Controls.Add(lblChampion);

            this.ResumeLayout(false);
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            var form = new AddTaskForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                _taskManager.AddTask(form.TaskName, form.TaskDescription, form.Priority);
                RefreshTaskListUI();
            }
        }

        private Panel pnlTaskList;
        private ProgressBar progressBar;
        private Label lblChampion;
    }

    /// <summary>
    /// Dialog for adding new task
    /// </summary>
    public partial class AddTaskForm : Form
    {
        public string TaskName { get; private set; }
        public string TaskDescription { get; private set; }
        public int Priority { get; private set; }

        public AddTaskForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 250);
            this.Name = "AddTaskForm";
            this.Text = "Add New Task";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Task Name Label
            Label lblTaskName = new Label
            {
                Text = "Task Name:",
                Location = new Point(20, 20),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblTaskName);

            // Task Name TextBox
            TextBox txtTaskName = new TextBox
            {
                Location = new Point(130, 20),
                Size = new Size(250, 20),
                Name = "txtTaskName"
            };
            this.Controls.Add(txtTaskName);

            // Description Label
            Label lblDescription = new Label
            {
                Text = "Description:",
                Location = new Point(20, 60),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblDescription);

            // Description TextBox
            TextBox txtDescription = new TextBox
            {
                Location = new Point(130, 60),
                Size = new Size(250, 60),
                Multiline = true,
                Name = "txtDescription"
            };
            this.Controls.Add(txtDescription);

            // Priority Label
            Label lblPriority = new Label
            {
                Text = "Priority:",
                Location = new Point(20, 140),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblPriority);

            // Priority Combo
            ComboBox cbPriority = new ComboBox
            {
                Location = new Point(130, 140),
                Size = new Size(250, 20),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Name = "cbPriority"
            };
            cbPriority.Items.AddRange(new[] { "High", "Medium", "Low" });
            cbPriority.SelectedIndex = 1;
            this.Controls.Add(cbPriority);

            // OK Button
            Button btnOK = new Button
            {
                Text = "OK",
                Location = new Point(200, 180),
                Size = new Size(80, 30),
                DialogResult = DialogResult.OK
            };
            btnOK.Click += (s, e) =>
            {
                TaskName = txtTaskName.Text;
                TaskDescription = txtDescription.Text;
                Priority = cbPriority.SelectedIndex + 1;
                this.Close();
            };
            this.Controls.Add(btnOK);

            // Cancel Button
            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(300, 180),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
        }
    }
}