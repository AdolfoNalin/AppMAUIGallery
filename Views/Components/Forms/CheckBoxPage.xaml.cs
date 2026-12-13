namespace AppMAUIGallery.Views.Components.Forms;

public partial class CheckBoxPage : ContentPage
{
	public CheckBoxPage()
	{
		InitializeComponent();
	}

    private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
		//Disparado toda vez que o checkbox e clicado

		bool isTrueOrFalse = e.Value;
		DisplayAlert("", $"Valor é { isTrueOrFalse}", "Fechar");
    }
}