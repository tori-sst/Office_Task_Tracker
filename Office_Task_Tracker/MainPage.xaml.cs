

using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks;

namespace Office_Task_Tracker
{ 
    public partial class MainPage : ContentPage
    {
        private string _filepath = Path.Combine("tasks.json");
        private TaskManager _taskManager = new TaskManager();
        public MainPage()
        {
            InitializeComponent();

            _taskManager.LoadTasksFromFile(_filepath);
            ResultLabel.Text = $"Loaded tasks: {_taskManager.AllTasks.Count}";

            RefreshTaskList();

            TaskTitleEntry.TextChanged += ClearResultLabel;
            TaskStatusEntry.TextChanged += ClearResultLabel;
            EmployeeNameEntry.TextChanged += ClearResultLabel;
        }
      
        private void ClearResultLabel(object? sender, TextChangedEventArgs e)
        {
            ResultLabel.Text = string.Empty;
        }

        private async void OnAddTaskButtonClicked(object? sender, EventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(EmployeeNameEntry.Text) &&
                !string.IsNullOrWhiteSpace(TaskTitleEntry.Text) &&
                !string.IsNullOrWhiteSpace(TaskStatusEntry.Text))
            {
                string TaskTitle = TaskTitleEntry.Text;
                string statusStr = TaskStatusEntry.Text;
                bool status = false;


                if (statusStr == "yes")
                {
                    status = true;

                }
                else if (statusStr == "no")
                {
                    status = false;

                }
              
                else
                {
                   await DisplayAlert("Input exception", "Use yes/no", "Okay");
                    return;
                }

                    int id = _taskManager.AllTasks.Count > 0
                    ? _taskManager.AllTasks.Max(t => t.Id) + 1
                    : 1;

                _taskManager.AddTasks(id, TaskTitle, status);
                RefreshTaskList();
                ResultLabel.Text = "Task successfully added";
            }
            else
            {
                 await DisplayAlert("Input exception", "Please populate all required fields", "Okay");
            }
        
        }
        private void OnCountTasksButtonClicked(object? sender, EventArgs e)
        {
           int pendingCount = _taskManager.GetIncopletedTasksCount();

            ResultLabel.Text = $"Pending tasks count: {pendingCount}" ;
        }
        private async void OnSaveTasksButtonClicked(object? sender, EventArgs e)
        {
            await _taskManager.SaveTasksToFile(_filepath);
            ResultLabel.Text = "Data successfully saved to file";
        }
        
        private void RefreshTaskList()
        {
            TasksListView.ItemsSource = null;
            TasksListView.ItemsSource = _taskManager.AllTasks;
        }

        private async void OnTaskSelected(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is TaskKeep selectedTask)
            {
              
                bool answer = await DisplayAlert("change status?",
                    $"Mark '{selectedTask.Title}' as {(selectedTask.Completed ? "incompleted" : "completed")}?",
                    "Yes", "No");

                if (answer)
                {
                    _taskManager.ToggleTaskStatus(selectedTask.Id);
                    await _taskManager.SaveTasksToFile(_filepath); 
                    RefreshTaskList(); 
                }

                
                ((CollectionView)sender).SelectedItem = null;
            }
        }


    }
}
