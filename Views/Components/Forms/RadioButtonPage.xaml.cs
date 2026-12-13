namespace AppMAUIGallery.Views.Components.Forms;

public partial class RadioButtonPage : ContentPage
{
	private string _value = "";
	public RadioButtonPage()
	{
		InitializeComponent();
	}

    private void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
		if(e.Value == true)
		{
			_value = ((RadioButton)sender).Value.ToString();
			DisplayAlert("RadioButton", $"Selected value: {_value}", "OK");
		}
    }
}