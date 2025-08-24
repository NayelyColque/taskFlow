using System;
using System.Collections.ObjectModel;
using System.Linq;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.ViewModels
{
    public class TaskViewModel : BindableObject
    {
        private readonly TaskService _taskService;
        public ObservableCollection<TaskItem> Tasks => _taskService.GetTasks();

        public TaskViewModel(TaskService taskService)
        {
            _taskService = taskService;
        }

        public void AddTask(TaskItem task) => _taskService.AddTask(task);
        public void UpdateTask(TaskItem task) => _taskService.UpdateTask(task);
        public void DeleteTask(int taskId) => _taskService.DeleteTask(taskId);
        public TaskItem GetTaskById(int taskId) => _taskService.GetTaskById(taskId);

        // Propriedades calculadas para Dashboard
        public int CompletedTasksCount => Tasks.Count(t => t.IsCompleted);
        public int PendingTasksCount => Tasks.Count(t => !t.IsCompleted && t.DueDate >= DateTime.Now);
        public int OverdueTasksCount => Tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Now);
        public IEnumerable<TaskItem> RecentTasks => Tasks.OrderByDescending(t => t.CreatedDate).Take(5);
    }
}
