using System.Windows.Input;

namespace AppMAUIGallery.Views.Components.Mains;

public partial class ImageButtonPage : ContentPage
{
    private int _contador;
    private bool _favorito;

    public ICommand CurtirCommand { get; }

    public ImageButtonPage()
    {
        InitializeComponent();

        CurtirCommand = new Command<string>(item =>
        {
            lblComando.Text = $"Command executado: curtiu {item}";
        });

        BindingContext = this;
    }

    private void OnContarClicked(object sender, EventArgs e)
    {
        _contador++;
        lblContador.Text = $"Cliques: {_contador}";
    }

    private void OnPressed(object sender, EventArgs e)
    {
        lblEstado.Text = "Estado: pressionado";
    }

    private void OnReleased(object sender, EventArgs e)
    {
        lblEstado.Text = "Estado: solto";
    }

    private void OnFavoritoClicked(object sender, EventArgs e)
    {
        _favorito = !_favorito;

        btnFavorito.Source = new FontImageSource
        {
            Glyph = _favorito ? "★" : "☆",
            Color = Color.FromArgb("#512BD4"),
            Size = 30
        };
    }
}