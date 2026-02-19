namespace ShellTabBarGhosting;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void ButtonClick(object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushModalAsync(new Modal());
    }
}