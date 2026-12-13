namespace AppMAUIGallery.Views.Components.Forms;

public partial class EntryPage : ContentPage
{
	public EntryPage()
	{
		InitializeComponent();
	}

    private void Entry_TextChanged(object sender, TextChangedEventArgs e)
    {
        //Disparado toda vez que o texto do Entry for alterado
        //e.NewTextValue = Atual texto ou caracteres digitados no Entry
        //e.OldTextValue = Texto ou caracteres digitados no Entry antes da alteração
    }

    private void Entry_Completed(object sender, EventArgs e)
    {
        //Evento disparado quando o usuário pressiona a tecla Enter ou Done (Tab) no teclado virtual
    }
}