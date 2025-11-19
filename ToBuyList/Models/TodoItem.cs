using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui;


namespace ToBuyList.Models
{
    public partial class TodoItem : ObservableObject
    {
        [ObservableProperty]
        private string title;
        [ObservableProperty]
        private bool isDone;

        public TextDecorations TextDecoration => IsDone ? TextDecorations.Strikethrough : TextDecorations.None;

        partial void OnIsDoneChanged(bool value)
        {
            OnPropertyChanged(nameof(TextDecoration));
        }
    }
}
