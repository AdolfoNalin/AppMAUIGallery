namespace AppMAUIGallery.Views.Components.Forms;

public partial class SliderPage : ContentPage
{
	public SliderPage()
	{
		InitializeComponent();
	}

    private void Slider_DragCompleted(object sender, EventArgs e)
    {
        //Quando termina de o arrasto no bolinha
        lblStatus.Text = "Drag Completed";
    }

    private void Slider_DragStarted(object sender, EventArgs e)
    {
        //Quando começa a arrastar ou esta arrastar a bolinha
        lblStatus.Text = "Drag Started";
    }

    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        //Acionado quando o valor é mudado
        lblValue.Text = e.NewValue.ToString();
    }
}