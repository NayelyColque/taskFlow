using System;
using System.Collections.ObjectModel;
using System.Linq;
using TaskFlow.Models;

namespace TaskFlow.Services
{
    public class TaskService
    {
        private ObservableCollection<TaskItem> _tasks;
        private int _nextId = 1;

        public TaskService()
        {
            _tasks = new ObservableCollection<TaskItem>();
            AddSampleTasks();
        }

        private void AddSampleTasks()
        {
            AddTask(new TaskItem
            {
                Title = "Reunião com equipe",
                Description = "Reunião semanal de alinhamento",
                DueDate = DateTime.Now.AddDays(1),
                Priority = Priority.Medium
            });

            AddTask(new TaskItem
            {
                Title = "Entregar relatório",
                Description = "Relatório trimestral de vendas",
                DueDate = DateTime.Now.AddDays(3),
                Priority = Priority.High
            });
        }

        public ObservableCollection<TaskItem> GetTasks() => _tasks;

        public void AddTask(TaskItem task)
        {
            task.Id = _nextId++;
            task.CreatedDate = DateTime.Now;
            _tasks.Add(task);
        }

        public void UpdateTask(TaskItem updatedTask)
        {
            var existingTask = _tasks.FirstOrDefault(t => t.Id == updatedTask.Id);
            if (existingTask != null)
            {
                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.DueDate = updatedTask.DueDate;
                existingTask.Priority = updatedTask.Priority;
                existingTask.IsCompleted = updatedTask.IsCompleted;
            }
        }

        public void DeleteTask(int taskId)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }

        public TaskItem GetTaskById(int taskId) => _tasks.FirstOrDefault(t => t.Id == taskId);
    }
}
