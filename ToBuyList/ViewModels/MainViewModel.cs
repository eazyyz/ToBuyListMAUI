using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToBuyList.Models;

namespace ToBuyList.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string newTaskTitle;

        public ObservableCollection<TodoItem> Tasks { get; set; } = new();

        [RelayCommand]
        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(NewTaskTitle))
                return;

            Tasks.Add(new TodoItem { Title = NewTaskTitle, IsDone = false });
            NewTaskTitle = string.Empty;
        }

        [RelayCommand]
        private void DeleteTask(TodoItem task)
        {
            Tasks.Remove(task);
        }

        [RelayCommand]
        private async Task EditTask(TodoItem task)
        {
            string newText = await Application.Current.MainPage.DisplayPromptAsync(
                "Редактирование",
                "введите изменённое название");

            if (!string.IsNullOrWhiteSpace(newText))
            {
                task.Title = newText;
            }
        }

    }
}
// sudo dotnet workload install maui-maccatalyst