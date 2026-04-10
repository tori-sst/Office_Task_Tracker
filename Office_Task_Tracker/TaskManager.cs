using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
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
        public async Task LoadTasksFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return;

            _allTasks.Clear();
            
            
            string json = await File.ReadAllTextAsync(filePath);
            _allTasks = JsonSerializer.Deserialize<List<TaskKeep>>(json);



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

       //json
        async public Task SaveTasksToFile(string filePath)
        {
            try
            {
                string json = JsonSerializer.Serialize(_allTasks);
                await File.WriteAllTextAsync(filePath, json);
            }
            catch (JsonException ex)
            {
                await Shell.Current.DisplayAlert("Ошибка", $"{ex.Message}", "Okay");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Ошибка доступа", $"{ex.Message}", "Okay");
            }

        }
        public void DeleteTask(TaskKeep task)
        {
            _allTasks.Remove(task);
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
