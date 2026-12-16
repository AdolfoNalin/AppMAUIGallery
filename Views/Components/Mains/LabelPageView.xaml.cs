namespace AppMAUIGallery.Views.Components.Mains;

public partial class LabelPageView : ContentPage
{
    public LabelPageView()
    {
        InitializeComponent();
    }

    private async void OnLinkTapped(object sender, TappedEventArgs e)
    {
        await Launcher.OpenAsync("https://learn.microsoft.com/dotnet/maui/");
    }
}