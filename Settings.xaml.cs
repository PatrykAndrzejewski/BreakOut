namespace BreakOut;

public partial class Settings : ContentPage
{
	public Settings()
	{
		InitializeComponent();
	}
    private async void Back_Settings(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}