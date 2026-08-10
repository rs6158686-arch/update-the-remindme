using System;
using System.Collections.Generic;
using System.Linq;
using Database.Entity;

namespace Business_Logic_Layer
{
    /// <summary>
    /// Task Manager Business Logic
    /// Handles daily task management, tracking, and notifications
    /// </summary>
    public class TaskManager
    {
        private DailyTaskList _currentTaskList;
        private TaskEntity _activeTask;
        private List<DailyTaskList> _taskHistory;

        public event EventHandler<TaskStatusChangedEventArgs> TaskStatusChanged;
        public event EventHandler<AllTasksCompletedEventArgs> AllTasksCompleted;
        public event EventHandler<TaskProgressEventArgs> TaskProgress;

        public TaskManager()
        {
            _taskHistory = new List<DailyTaskList>();
            InitializeDailyTaskList();
        }

        /// <summary>
        /// Initialize or get today's task list
        /// </summary>
        public void InitializeDailyTaskList()
        {
            var today = DateTime.Now.Date;
            var existingList = _taskHistory.FirstOrDefault(t => t.TaskDate.Date == today);

            if (existingList != null)
            {
                _currentTaskList = existingList;
            }
            else
            {
                _currentTaskList = new DailyTaskList { TaskDate = today };
                _taskHistory.Add(_currentTaskList);
            }

            SetActiveTask();
        }

        /// <summary>
        /// Add a new task to today's list
        /// </summary>
        public void AddTask(string taskName, string description = "", int priority = 2)
        {
            if (_currentTaskList == null)
                InitializeDailyTaskList();

            var newTask = new TaskEntity
            {
                TaskId = GenerateTaskId(),
                TaskName = taskName,
                Description = description,
                Priority = priority,
                DisplayOrder = _currentTaskList.Tasks.Count + 1,
                IsCompleted = false
            };

            _currentTaskList.Tasks.Add(newTask);
            SetActiveTask();
        }

        /// <summary>
        /// Mark task as completed and move to next
        /// </summary>
        public void CompleteTask(int taskId)
        {
            var task = _currentTaskList.Tasks.FirstOrDefault(t => t.TaskId == taskId);
            if (task != null && !task.IsCompleted)
            {
                task.IsCompleted = true;
                task.CompletedDate = DateTime.Now;

                OnTaskStatusChanged(new TaskStatusChangedEventArgs
                {
                    TaskId = taskId,
                    TaskName = task.TaskName,
                    NewStatus = TaskStatus.Completed
                });

                // Move to next task
                MoveToNextTask();

                // Check if all tasks completed
                if (AreAllTasksCompleted())
                {
                    _currentTaskList.AllTasksCompleted = true;
                    _currentTaskList.CompletedDateTime = DateTime.Now;

                    OnAllTasksCompleted(new AllTasksCompletedEventArgs
                    {
                        CompletedDateTime = DateTime.Now,
                        TotalTasks = _currentTaskList.Tasks.Count,
                        TaskListDate = _currentTaskList.TaskDate
                    });
                }
            }
        }

        /// <summary>
        /// Move to next incomplete task
        /// </summary>
        private void MoveToNextTask()
        {
            _activeTask = _currentTaskList.Tasks.FirstOrDefault(t => !t.IsCompleted);
            
            if (_activeTask != null)
            {
                OnTaskProgress(new TaskProgressEventArgs
                {
                    CurrentTaskId = _activeTask.TaskId,
                    CurrentTaskName = _activeTask.TaskName,
                    CompletedTasksCount = _currentTaskList.Tasks.Count(t => t.IsCompleted),
                    TotalTasksCount = _currentTaskList.Tasks.Count
                });
            }
        }

        /// <summary>
        /// Set the first incomplete task as active
        /// </summary>
        private void SetActiveTask()
        {
            _activeTask = _currentTaskList?.Tasks.FirstOrDefault(t => !t.IsCompleted);
        }

        /// <summary>
        /// Get active task
        /// </summary>
        public TaskEntity GetActiveTask()
        {
            return _activeTask;
        }

        /// <summary>
        /// Get all tasks for today
        /// </summary>
        public List<TaskEntity> GetTodaysTasks()
        {
            return _currentTaskList?.Tasks ?? new List<TaskEntity>();
        }

        /// <summary>
        /// Check if all tasks are completed
        /// </summary>
        public bool AreAllTasksCompleted()
        {
            if (_currentTaskList == null || _currentTaskList.Tasks.Count == 0)
                return false;

            return _currentTaskList.Tasks.All(t => t.IsCompleted);
        }

        /// <summary>
        /// Get progress percentage
        /// </summary>
        public double GetProgressPercentage()
        {
            if (_currentTaskList == null || _currentTaskList.Tasks.Count == 0)
                return 0;

            var completedCount = _currentTaskList.Tasks.Count(t => t.IsCompleted);
            return (completedCount * 100.0) / _currentTaskList.Tasks.Count;
        }

        /// <summary>
        /// Clear today's tasks (reset for new day)
        /// </summary>
        public void ClearTodaysTasks()
        {
            if (_currentTaskList != null)
            {
                _currentTaskList.Tasks.Clear();
                _activeTask = null;
            }
        }

        /// <summary>
        /// Generate unique task ID
        /// </summary>
        private int GenerateTaskId()
        {
            return _currentTaskList.Tasks.Count > 0 
                ? _currentTaskList.Tasks.Max(t => t.TaskId) + 1 
                : 1;
        }

        // Events
        protected virtual void OnTaskStatusChanged(TaskStatusChangedEventArgs e)
        {
            TaskStatusChanged?.Invoke(this, e);
        }

        protected virtual void OnAllTasksCompleted(AllTasksCompletedEventArgs e)
        {
            AllTasksCompleted?.Invoke(this, e);
        }

        protected virtual void OnTaskProgress(TaskProgressEventArgs e)
        {
            TaskProgress?.Invoke(this, e);
        }
    }

    // Event Args
    public enum TaskStatus
    {
        Active,
        Completed,
        Pending
    }

    public class TaskStatusChangedEventArgs : EventArgs
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; }
        public TaskStatus NewStatus { get; set; }
    }

    public class AllTasksCompletedEventArgs : EventArgs
    {
        public DateTime CompletedDateTime { get; set; }
        public int TotalTasks { get; set; }
        public DateTime TaskListDate { get; set; }
    }

    public class TaskProgressEventArgs : EventArgs
    {
        public int CurrentTaskId { get; set; }
        public string CurrentTaskName { get; set; }
        public int CompletedTasksCount { get; set; }
        public int TotalTasksCount { get; set; }
    }
}