using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ToDoListApp.Interfaces;
using ToDoListApp.Models;

namespace ToDoListApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ITaskService _taskService;
        public ObservableCollection<TaskItem> Tasks { get; set; } = new();
        public string NewTaskTitle { get; set; }
        public ICommand LoadTasksCommand { get; }        
        public ICommand ToggleCompleteCommand { get; }
        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel(ITaskService taskService)
        {
            _taskService = taskService;

            LoadTasksCommand = new Command(async () => await LoadTasksAsync());                   
            ToggleCompleteCommand = new Command<int>(async (id) => await ToggleCompleteAsync(id));

            LoadTasksCommand.Execute(null);
        }

        public async Task LoadTasksAsync()
        {
            var tasks = await _taskService.GetTasksAsync();
            Tasks.Clear();
            foreach (var task in tasks)
                Tasks.Add(task);
        }

        public async Task AddTaskAsync(string taskDescription)
        {
            if (!string.IsNullOrWhiteSpace(taskDescription))
            {
                await _taskService.AddTaskAsync(taskDescription);
                taskDescription = string.Empty;
                await LoadTasksAsync();
                OnPropertyChanged(nameof(taskDescription));
            }
        }
        public async Task UpdateTaskAsync(TaskItem task)
        {
            await _taskService.UpdateTaskAsync(task);
        }

        public async Task DeleteTaskAsync(int id)
        {
            await _taskService.DeleteTaskAsync(id);
        }

        public async Task ToggleCompleteAsync(int id)
        {
            await _taskService.ToggleCompleteAsync(id);
            await LoadTasksAsync();
        }

        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
