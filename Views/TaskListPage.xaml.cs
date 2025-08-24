using TaskFlow.ViewModels;
using TaskFlow.Models;

namespace TaskFlow.Views
{
    public partial class TaskListPage : ContentPage
    {
        private readonly TaskViewModel _viewModel;

        public TaskListPage(TaskViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        private async void OnTaskSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is TaskItem selectedTask)
            {
                await Navigation.PushAsync(new TaskDetailPage(_viewModel, selectedTask));
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}
