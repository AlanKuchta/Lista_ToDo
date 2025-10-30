using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace TodoApp
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<TodoItem> Tasks;
        private readonly string dataFile = "data.json";

        public MainWindow()
        {
            InitializeComponent();
            LoadTasks();
            TaskList.ItemsSource = Tasks;
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                Tasks.Add(new TodoItem { Text = TaskInput.Text, IsDone = false });
                TaskInput.Clear();
                SaveTasks();
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is TodoItem item)
            {
                Tasks.Remove(item);
                SaveTasks();
            }
        }

        private void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            SaveTasks();
        }

        private void LoadTasks()
        {
            if (File.Exists(dataFile))
            {
                string json = File.ReadAllText(dataFile);
                Tasks = JsonSerializer.Deserialize<ObservableCollection<TodoItem>>(json)
                        ?? new ObservableCollection<TodoItem>();
            }
            else
            {
                Tasks = new ObservableCollection<TodoItem>();
            }
        }

        private void SaveTasks()
        {
            string json = JsonSerializer.Serialize(Tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dataFile, json);
        }
    }
}
