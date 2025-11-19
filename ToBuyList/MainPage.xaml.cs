namespace ToBuyList;
using ToBuyList.ViewModels;
public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
}


