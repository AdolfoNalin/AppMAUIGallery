namespace AppMAUIGallery.Views.Components.Mains;

public partial class ImageButtonPage : ContentPage
{
	private bool _IsOffOrOn = false;
	public ImageButtonPage()
	{
		InitializeComponent();
	}

    private void Image_Clicked(object sender, EventArgs e)
    {
		_IsOffOrOn = !_IsOffOrOn;

		if (_IsOffOrOn)
		{
			imgPower.Source = ImageSource.FromFile("Resources/Image/poweron.png");
		}
		else
		{
            imgPower.Source = ImageSource.FromFile("Resources/Image/poweroff.png");
        }
    }
}