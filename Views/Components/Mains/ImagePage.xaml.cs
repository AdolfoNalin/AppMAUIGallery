namespace AppMAUIGallery.Views.Components.Mains;

public partial class ImagePage : ContentPage
{
	public ImagePage()
	{
		InitializeComponent();
		/* Imagem01.Source = ImageSource.FromUri
		 Image.Source pode ter 4 formas diferentes

			- ImageSource.FromUrl(new Url(""));
			- ImageSource.FromResources
			- ImageSource.FromStream
			- ImageSource.FromFile 
		 */
	}
}