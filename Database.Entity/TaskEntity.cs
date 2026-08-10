using System;
using System.Collections.Generic;

namespace Database.Entity
{
    /// <summary>
    /// Daily Task Entity for Task Manager
    /// </summary>
    public class TaskEntity
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public int Priority { get; set; } // 1-High, 2-Medium, 3-Low
        public int DisplayOrder { get; set; }

        public TaskEntity()
        {
            CreatedDate = DateTime.Now;
            IsCompleted = false;
        }
    }

    /// <summary>
    /// Daily Task List Container
    /// </summary>
    public class DailyTaskList
    {
        public int TaskListId { get; set; }
        public DateTime TaskDate { get; set; }
        public List<TaskEntity> Tasks { get; set; }
        public bool AllTasksCompleted { get; set; }
        public DateTime? CompletedDateTime { get; set; }

        public DailyTaskList()
        {
            Tasks = new List<TaskEntity>();
            AllTasksCompleted = false;
            TaskDate = DateTime.Now;
        }
    }
}