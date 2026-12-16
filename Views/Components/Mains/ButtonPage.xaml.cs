using System.Windows.Input;

namespace AppMAUIGallery.Views.Components.Mains;

public partial class ButtonPage : ContentPage
{
    private int _contador;

    public ICommand SaudarCommand { get; }

    public ButtonPage()
    {
        InitializeComponent();

        SaudarCommand = new Command<string>(nome =>
        {
            lblComando.Text = $"Command executado: Olá, {nome}!";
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

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        btnSalvar.IsEnabled = false;
        btnSalvar.Text = "Salvando...";

        await Task.Delay(2000);

        btnSalvar.Text = "Salvar";
        btnSalvar.IsEnabled = true;
    }
}