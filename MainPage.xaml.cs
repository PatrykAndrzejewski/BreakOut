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
        private void Start_Clicked(object sender, EventArgs e)
        {
            
        }

        // Level Select button
        private void LevelSelect_Clicked(object sender, EventArgs e)
        {
            
        }

        // Setting button 
        private void Settings_Clicked(object sender, EventArgs e)
        {
            
        }

        // close button
        // closes the application when the Quit button is clicked
        private void Quit_Clicked(object sender, EventArgs e)
        {
            Application.Current?.Quit();
        }

    }
}
