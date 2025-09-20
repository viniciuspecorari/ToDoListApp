using Microsoft.Extensions.Logging;
using SQLite;
using System.Threading.Tasks;
using ToDoListApp.Data;
using ToDoListApp.Interfaces;
using ToDoListApp.Models;

namespace ToDoListApp.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ILogger<TaskRepository> _logger;
        SQLiteAsyncConnection database;

        public TaskRepository(ILogger<TaskRepository> logger)
        {
            _logger = logger;
        }
        async Task Init()
        {
            if (database is not null)
                return;

            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            var result = await database.CreateTableAsync<TaskItem>();
        }

        public async Task CreateTaskAsync(TaskItem task)
        {
            await Init();
            await database.InsertAsync(task);
        }

        public async Task DeleteTaskAsync(int taskId)
        {
            await Init();
            var task = await database.Table<TaskItem>().Where(t => t.Id == taskId).FirstOrDefaultAsync();            
            await database.DeleteAsync(task);
        }

        public async Task<TaskItem?> GetTaskItemAsync(int taskId)
        {
            await Init();
            return await database.Table<TaskItem>().Where(t => t.Id == taskId).FirstOrDefaultAsync();
        }

        public async Task<List<TaskItem>> GetTaskItemsAsync()
        {
            await Init();
            return await database.Table<TaskItem>().ToListAsync();
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            await Init();
            await database.UpdateAsync(task);
        }
    }
}
