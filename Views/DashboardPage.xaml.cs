using TaskFlow.ViewModels;

namespace TaskFlow.Views
{
    public partial class DashboardPage : ContentPage
    {
        private readonly TaskViewModel _viewModel;

        public DashboardPage(TaskViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        private async void OnCreateTaskClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreateTaskPage(_viewModel));
        }

        private async void OnViewTasksClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TaskListPage(_viewModel));
        }

        private async void OnSettingsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Configurações", "Em desenvolvimento", "OK");
        }
    }
}
