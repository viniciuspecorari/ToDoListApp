using System.Threading.Tasks;
using ToDoListApp.Models;
using ToDoListApp.ViewModels;

namespace ToDoListApp
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        private async void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.BindingContext is TaskItem task)
            {
                await _viewModel.UpdateTaskAsync(task);
            }
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is TaskItem task)
            {
                await _viewModel.DeleteTaskAsync(task.Id);
                await _viewModel.LoadTasksAsync();
            }
        }

        private async void Entry_Unfocused(object sender, FocusEventArgs e)
        {
            if (sender is Entry entry && entry.BindingContext is TaskItem task)
            {
                await _viewModel.UpdateTaskAsync(task);
                await _viewModel.LoadTasksAsync();
            }
        }

        private async void Entry_Unfocused_1(object sender, FocusEventArgs e)
        {
            if (sender is Entry entry)
            {
                string textoDigitado = entry.Text;
                entry.Text = "";

                // Aqui você pode chamar um método da ViewModel, por exemplo:
                await _viewModel.AddTaskAsync(textoDigitado);
                await _viewModel.LoadTasksAsync();
                
            }

        }
    }

}
