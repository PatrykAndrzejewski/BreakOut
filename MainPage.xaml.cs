using Microsoft.Maui.Graphics.Text;
using System.Collections.ObjectModel;

namespace BreakOut
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            LevelPicker.ItemsSource = Levels;
            LevelPicker.SelectedIndex = 0;
        }

        //start button
        private async void Start_Clicked(object sender, EventArgs e)
        {
            int level = LevelPicker.SelectedIndex + 1;
            await Shell.Current.GoToAsync($"Game?level={level}");
        }

        private ObservableCollection<string> Levels = new ObservableCollection<string>()
        {
            "Level 1",
            "Level 2",
            "Level 3"
        };



        // Level Select button
        //private async void LevelSelect_Clicked(object sender, EventArgs e)
        //{
        //  await Shell.Current.GoToAsync("LevelSelect");
        //}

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
