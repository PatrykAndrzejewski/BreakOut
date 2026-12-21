namespace BreakOut;

public partial class Game : ContentPage
{
	public Game()
	{
		InitializeComponent();
        
        

	}

    //a field with the countdown timer that runs the game after its done
    private async Task Count_down()
    {
        //gets rid of the start button and makes the countdown visible
        StartButton.IsVisible = false;
        CountDown.IsVisible = true;

        //loop that goes down from 3 to 1
        for (int i = 3; i > 0; i--)
        {
            //changes to text inside of countdown to i
            CountDown.Text = i.ToString();

            //counts 1 sec at a time
            await Task.Delay(1000);
        }

        //verifies that the countdown is done and changes the text to gl for one sec
        CountDown.Text = "GL";
        await Task.Delay(1000);
        //gets rid of the countdown and starts the game
        CountDown.IsVisible = false;
        GameRun();
    }



    //field that runs when the game is started
    private async Task GameRun()
    {
        

        
    }
    private async void Back_Game(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
    private void Start_Game_Click(object sender,EventArgs e)
    {

        Count_down();
    }
}