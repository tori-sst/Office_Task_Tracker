using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office_Task_Tracker
{
    public class TaskKeep
    {
        //class about a task
        public int Id { get; private set; }
        public string Title { get; set; } = string.Empty;

        public bool Completed { get; set; }


        //constructor
        public TaskKeep(int id, string title, bool completed)
        {
            Id = id;
            Title = title;
            Completed = completed;
        }
    }
    public class TaskManager
    {
        private List<TaskKeep> _allTasks = new List<TaskKeep>();

        public IReadOnlyList<TaskKeep> AllTasks => _allTasks;

        //we need this 'cause our program has to work with the task we saved earlier 
        public void LoadTasksFromFile(string filepath)
        {
            if (!File.Exists(filepath)) return;

            _allTasks.Clear();
            var lines = File.ReadAllLines(filepath);
            foreach (var line in lines)
            {
                var parts = line.Split(':');
                if (parts.Length == 3)
                {
                    _allTasks.Add(new TaskKeep(int.Parse(parts[0]), parts[1], bool.Parse(parts[2])));
                }
            }
        }



        public void AddTasks(int id, string title, bool completed)
        {
            if (AllTasks.Any(p => p.Id == id))
            {
                throw new ArgumentException($"Задача с id {id} уже существует");

            }
            else
            {
                _allTasks.Add(new TaskKeep(id, title, completed));
            }

        }

        public int GetIncopletedTasksCount()
        {
            return AllTasks.Where(p => p.Completed == false).Count();
        }
        public List<string> GetTaskTitles()
        {
            return AllTasks.Select(p => p.Title).ToList();
        }

        async public void SaveTasksToFile(string filePath)
        {
            try
            {
                using (StreamWriter wr = new StreamWriter(filePath, false))
                {
                    foreach (var item in AllTasks)
                    {
                        wr.WriteLine($"{item.Id}:{item.Title}:{item.Completed}");
                    }

                }
            }
            catch (IOException ex)
            {
                await Shell.Current.DisplayAlert("Ошибка", $"{ex.Message}", "Okay");
            }

        }

        public void ToggleTaskStatus(int id)
        {
            var task = _allTasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.Completed = !task.Completed;
            }
        }
    }
}
