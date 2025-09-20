using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoListApp.Models;

namespace ToDoListApp.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetTasksAsync();
        Task AddTaskAsync(string title);
        Task UpdateTaskAsync(TaskItem task);
        Task DeleteTaskAsync(int id);
        Task ToggleCompleteAsync(int id);
    }
}
