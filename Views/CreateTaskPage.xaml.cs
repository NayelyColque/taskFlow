using TaskFlow.Models;
using TaskFlow.ViewModels;

namespace TaskFlow.Views
{
    public partial class CreateTaskPage : ContentPage
    {
        private readonly TaskViewModel _viewModel;
        private TaskItem _editingTask;

        public CreateTaskPage(TaskViewModel viewModel, TaskItem taskToEdit = null)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _editingTask = taskToEdit;

            if (_editingTask != null)
            {
                Title = "Editar Tarefa";
                TitleEntry.Text = _editingTask.Title;
                DescriptionEditor.Text = _editingTask.Description;
                DueDatePicker.Date = _editingTask.DueDate;
                PriorityPicker.SelectedItem = _editingTask.Priority.ToString();
            }
            else
            {
                Title = "Nova Tarefa";
                DueDatePicker.Date = DateTime.Now.AddDays(1);
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            {
                await DisplayAlert("Erro", "Digite um título.", "OK");
                return;
            }

            var task = new TaskItem
            {
                Title = TitleEntry.Text,
                Description = DescriptionEditor.Text,
                DueDate = DueDatePicker.Date,
                Priority = Enum.Parse<Priority>(PriorityPicker.SelectedItem.ToString())
            };

            if (_editingTask != null)
            {
                task.Id = _editingTask.Id;
                task.IsCompleted = _editingTask.IsCompleted;
                task.CreatedDate = _editingTask.CreatedDate;
                _viewModel.UpdateTask(task);
                await DisplayAlert("Sucesso", "Tarefa atualizada!", "OK");
            }
            else
            {
                _viewModel.AddTask(task);
                await DisplayAlert("Sucesso", "Tarefa criada!", "OK");
            }

            await Navigation.PopAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
