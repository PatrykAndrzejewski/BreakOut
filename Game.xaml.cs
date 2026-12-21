namespace BreakOut;

public partial class Game : ContentPage
{
	public Game()
	{
		InitializeComponent();

	}
    private async void Back_Game(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}