using TaskFlow.Models;
using TaskFlow.ViewModels;

namespace TaskFlow.Views
{
    public partial class TaskDetailPage : ContentPage
    {
        private readonly TaskViewModel _viewModel;
        private readonly TaskItem _task;

        public TaskDetailPage(TaskViewModel viewModel, TaskItem task)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _task = task;
            BindingContext = _task;
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreateTaskPage(_viewModel, _task));
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert("Confirmar", $"Excluir '{_task.Title}'?", "Sim", "Não");
            if (confirm)
            {
                _viewModel.DeleteTask(_task.Id);
                await DisplayAlert("Sucesso", "Tarefa excluída!", "OK");
                await Navigation.PopToRootAsync();
            }
        }

        private async void OnToggleCompleteClicked(object sender, EventArgs e)
        {
            _task.IsCompleted = !_task.IsCompleted;
            _viewModel.UpdateTask(_task);
            await DisplayAlert("Sucesso", $"Tarefa marcada como {(_task.IsCompleted ? "concluída" : "pendente")}!", "OK");
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
