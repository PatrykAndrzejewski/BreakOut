using Microsoft.Maui.Graphics.Text;

namespace BreakOut
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        //start button
        private async void Start_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("Game");
        }

        // Level Select button
        private async void LevelSelect_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("LevelSelect");
        }

        // Setting button 
        private async void Settings_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("Settings");
        }

        // close button
        // closes the application when the Quit button is clicked
        private void Quit_Clicked(object sender, EventArgs e)
        {
            Application.Current?.Quit();
        }

    }
}
