using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoListApp.Interfaces;
using ToDoListApp.Models;

namespace ToDoListApp.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<TaskItem>> GetTasksAsync() => await _repository.GetTaskItemsAsync();

        public async Task AddTaskAsync(string title)
        {
            var task = new TaskItem { Title = title, IsCompleted = false };
            await _repository.CreateTaskAsync(task);
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            await _repository.UpdateTaskAsync(task);
        }


        public async Task DeleteTaskAsync(int id)
        {
            await _repository.DeleteTaskAsync(id);
        }

        public async Task ToggleCompleteAsync(int id)
        {
            var tasks = await _repository.GetTaskItemsAsync();
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                await _repository.UpdateTaskAsync(task);
            }
        }
    }
}
