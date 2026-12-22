
namespace BreakOut;

public partial class Settings : ContentPage
{
    private List<string> ColourOption = new List<string>
    {
        "White",
        "Red",
        "Blue",
        "Green",
        "Orange",
        "Pink",
        "Purple",
        "MidnightBlue",

    };

    private List<string> DifficultyOptions = new List<string>
    {
        "Easy",
        "Medium",
        "Hard"
    };
    public Settings()
	{
		InitializeComponent();

        PaddleColourPicker.ItemsSource = ColourOption;//paddle colour picker options
        BallCoulourPicker.ItemsSource = ColourOption;//ball colour picker options
        BrickColourPicker.ItemsSource = ColourOption;//brick colour picker options

        DifficultyPicker.ItemsSource = DifficultyOptions;//difficulty picker options

        loadSettings();//loads the settings from the settings file
    }

    private async void Save_Settings(object sender, EventArgs e)
    {
        // Save the selected settings to preferences
        Preferences.Set("PaddleColour", PaddleColourPicker.SelectedItem?.ToString());
        Preferences.Set("BallColour", BallCoulourPicker.SelectedItem?.ToString());
        Preferences.Set("BrickColour", BrickColourPicker.SelectedItem?.ToString());
        Preferences.Set("Difficulty", DifficultyPicker.SelectedItem?.ToString());
    }

    private void loadSettings()
    {
        PaddleColourPicker.SelectedItem = Preferences.Get("PaddleColour", "White");
        BallCoulourPicker.SelectedItem = Preferences.Get("BallColour", "Pink");
        BrickColourPicker.SelectedItem = Preferences.Get("BrickColour", "Red");
        DifficultyPicker.SelectedItem = Preferences.Get("Difficulty", "Medium");
    }
    private async void Back_Settings(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}