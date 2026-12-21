namespace BreakOut;

public partial class LevelSelect : ContentPage
{
	public LevelSelect()
	{
		InitializeComponent();
	}
    private async void Back_LevelSelect(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}