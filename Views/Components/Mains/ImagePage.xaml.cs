namespace AppMAUIGallery.Views.Components.Mains;

public partial class ImagePage : ContentPage
{
    private int _toques;
    private bool _alternativa;

    public ImagePage()
    {
        InitializeComponent();
    }

    private void OnImagemTapped(object sender, TappedEventArgs e)
    {
        _toques++;
        lblToques.Text = $"Toques na imagem: {_toques}";
    }

    private void OnTrocarClicked(object sender, EventArgs e)
    {
        _alternativa = !_alternativa;

        imgTroca.Source = _alternativa
            ? new FontImageSource
            {
                Glyph = "★",
                Color = Color.FromArgb("#512BD4"),
                Size = 60
            }
            : ImageSource.FromFile("dotnet_bot.png");
    }
}