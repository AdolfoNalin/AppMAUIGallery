namespace AppMAUIGallery.Views.Components.Forms;

public partial class PickerPage : ContentPage
{
	public PickerPage()
	{
		InitializeComponent();
	}

    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
		//Mostra o item selecionado de acordo com o Index 
		var component = ((Picker)sender);

		string status = component.SelectedItem.ToString();

		DisplayAlert("Capitura", status, "Fechar");
    }
}