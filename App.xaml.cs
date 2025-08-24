using TaskFlow.Services;
using TaskFlow.ViewModels;
using TaskFlow.Views;

namespace TaskFlow
{
    public partial class App : Application
    {
        public static TaskService TaskService { get; private set; }
        public static TaskViewModel TaskViewModel { get; private set; }

        public App()
        {
            InitializeComponent();

            TaskService = new TaskService();
            TaskViewModel = new TaskViewModel(TaskService);

            MainPage = new NavigationPage(new DashboardPage(TaskViewModel));
        }
    }
}
