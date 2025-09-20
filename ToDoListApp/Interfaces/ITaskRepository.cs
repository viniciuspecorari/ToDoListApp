using ToDoListApp.Models;

namespace ToDoListApp.Interfaces
{
    public interface ITaskRepository
    {
        Task CreateTaskAsync(TaskItem task);
        Task UpdateTaskAsync(TaskItem task);
        Task DeleteTaskAsync(int id);
        Task<List<TaskItem>> GetTaskItemsAsync();
        Task<TaskItem?> GetTaskItemAsync(int taskId);
    }
}
