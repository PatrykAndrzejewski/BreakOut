
using System.Diagnostics;
//this adds a way to acuratly tell time got it from
//https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics?view=net-11.0

namespace BreakOut;

[QueryProperty(nameof(SelectedLevel), "level")]
public partial class Game : ContentPage
{
	public Game()
	{
		InitializeComponent();
	}

    //veriables
    //game running check
    private bool gameRunning = false;
    //ball variables
    //ball starting position
    private double ball_x = 0.5;
    private double ball_y = 0.5;

    //ballSpeed on axis
    private double ball_speedx = 0.000;
    private double ball_speedy = 0.005;

    //lives veriables
    private int maxLives = 8;
    private int livesRemaining;
    //a list that holds the bricks
    private List<BoxView> Bricks = new List<BoxView>();

    //levels
    private int currentLevel = 1;

    //colour
    private Color brickColour = Colors.Red;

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

    private List<Color> ColourValues = new List<Color>
    {

        Colors.White,
        Colors.Red,
        Colors.Blue,
        Colors.Green,
        Colors.Orange,
        Colors.Pink,
        Colors.Purple,
        Colors.MidnightBlue
    };

    public string SelectedLevel
    {
        set
        {
            currentLevel = int.Parse(value);
        }
    }

    //score
    private int score = 0;
    private int elapsedSeconds = 0;
    private Stopwatch gameTimer = new Stopwatch();//adds a stopwatch object that keeps the time elapsed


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
        CountDown.Text = "GoodLuck";
        await Task.Delay(1000);
        //gets rid of the countdown and starts the game
        CountDown.IsVisible = false;
        await GameRun();
    }



    //async method that runs the game
    private async Task GameRun()
    {
        //applies the settings from the settings page
        ApplySettings();
        //makes the game visible
        GameArea.IsVisible = true;

        //bricks setup
        LoadLevel(currentLevel);

        //lives update
        livesRemaining = maxLives;
        Lives.IsVisible = true;
        UpdateLives();

        //sets gameRunning to true
        gameRunning = true;

        //score
        score = 0;
        ScoreScreen.Text = "Score: 0";
        gameTimer.Restart();
        

        while (gameRunning)
        {
            if (GameArea.Width > 0 && GameArea.Height > 0)//makes sure the game area is a valid shap before running it
            {
                int previousLives = livesRemaining;

                MovePinBall();
                UpdateTimer();

                if (!gameRunning)
                    break;

                if (previousLives == livesRemaining)
                {
                    PaddleCollision();
                    BrickCollision();
                    CheckWin();
                }

            }

            await Task.Delay(10);//sets the speed of the game
        }
        
    }

    private void Mouse_moved(object sender, PointerEventArgs e)
    {
        var position = e.GetPosition(GameArea);

        if(position.HasValue)
            MovePaddle(position.Value.X);
    }
    //moves the paddle when the screen is tapped
    private void Screen_Tapped(object sender, TappedEventArgs e)
    {
        var position = e.GetPosition(GameArea);//gets the position of the tap on the screen
        if (position.HasValue)
            MovePaddle(position.Value.X);//if the position is valid it moves the paddle
    }

    //moves the paddle based on the mouse position on the screen
    private void MovePaddle(double a)
    {
        double paddleWidth = GameArea.Width * 0.2;//sets the paddle width based on the screen size

        if (GameArea.Width <= 0)
            return;//if the screeb width is not a valid size it dosent run

        double position = (a - paddleWidth / 2) / (GameArea.Width - paddleWidth);//sets the paddle position based on the mouse position and the screen size

        position = Math.Clamp(position, 0, 1);//makes sure the paddle dosent go off the screen

        AbsoluteLayout.SetLayoutBounds(Paddle, new Rect(position, 0.95, 0.2, 0.025));//sets the paddle position and size

    }

    //ball movement method
    private void MovePinBall()
    {

        ball_x += ball_speedx;//subscribes the ball position x to the ball speed x
        ball_y += ball_speedy;//dose the same thing for y cordinates

        if (ball_x <= 0 || ball_x >= 1)
            ball_speedx = -ball_speedx;//reverses the ball movement when the ball hits the side of the screen
        if (ball_y <= 0)
            ball_speedy = -ball_speedy;
        if (ball_y >= 1)//if the ball hits the bottomn of the screen it is GameOver
        {
            LoseLife();
            return;
        }

        double ballSize = Math.Min(GameArea.Width, GameArea.Height) * 0.025;//changes the ball size based on the screen size

        AbsoluteLayout.SetLayoutBounds(
            PinBall, new Rect(ball_x, ball_y, ballSize, ballSize));//sets the ball position and size
    }

    private void PaddleCollision()
    {
        if (PinBall.Bounds.IntersectsWith(Paddle.Bounds) && ball_speedy > 0) // checks the paddle bounds hit the ball
        {
            

            double paddleCenter = Paddle.X + Paddle.Width / 2;//gets the center of the paddle
            double ballCenter = PinBall.X + PinBall.Width / 2;//gets the center of the ball

            double hitPosition = (ballCenter - paddleCenter) / (Paddle.Width / 2);//gets the position of the ball hit on the paddle

            hitPosition = Math.Clamp(hitPosition, -1, 1);//makes sure the hit position is valid

            ball_speedx = hitPosition * 0.005;//changes the ball speed based on the hit position
            ball_speedy = -ball_speedy;//reverses the ball direction when it hits the paddle
        }
    }

    //bricks
    private void GenerateBricks(int rows, int columns)
    {
        double spacing = 0.01;

        double brickWidth = (1.0 / columns) - spacing;
        double brickhight = 0.04;

        for (int row = 0;row < rows;row++)
        {
            for (int col = 0;col < columns;col++)
            {
                BoxView brick = new BoxView();

                brick.Color = brickColour;
                brick.InputTransparent = true;

                double x = (col * (brickWidth + spacing) + spacing / 2) / (1 - brickWidth);

                double y = row * 0.05 + 0.02;

                AbsoluteLayout.SetLayoutFlags(brick, Microsoft.Maui.Layouts.AbsoluteLayoutFlags.All);

                AbsoluteLayout.SetLayoutBounds(brick, new Rect(x, y, brickWidth, brickhight));

                GameArea.Children.Add(brick);
                Bricks.Add(brick);
            }
        }
    }

    //load level hear for a bit befor i make le level select
    private void LoadLevel(int level)
    {
        switch (level)
        {
            case 1:
                GenerateBricks(2, 5);
                break;

            case 2:
                GenerateBricks(3, 8);
                break;

            case 3:
                GenerateBricks(5, 10);
                break;

          
        }
    }

    //brick collision
    private void BrickCollision()
    {
        for  (int i = 0;i< Bricks.Count; i++)
        {
            if (PinBall.Bounds.IntersectsWith(Bricks[i].Bounds))
            {
                ball_speedy = -ball_speedy;

                GameArea.Children.Remove(Bricks[i]);

                Bricks.RemoveAt(i);

                //adds points for each hit broken brick
                score += 100;//adds 100 points for each brick can be changed later ima keep it like this for now
                ScoreScreen.Text = $"Score: {score}";//updates the score screen with the new score

                break;
            }
        }
        
    }

    //game over method
    private void GameOver()
    {

        gameRunning = false;//stops the game
        gameTimer.Stop();//stops the timer

        PinBall.IsVisible = false;//makes the ball disapear
        Paddle.IsVisible = false;//makes the paddle disapear
        GameArea.IsVisible = false;//makes the game area disapear

        CountDown.Text = "Game Over Buddy";//makes the countdown text say game over
        CountDown.IsVisible = true;//makes the countdown apear
    }

    //lives method
    private void UpdateLives()
    {
        Lives.Children.Clear();//clears the lives stack layout
        Lives.ColumnDefinitions.Clear();//clears the lives column definitions

        for(int i =  0;i < maxLives; i++)
        {
            Lives.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });//adds a column definition for each life

        }

        for(int i = 0; i<livesRemaining;i++)
        {
            Image lifeImage = new Image();

            lifeImage.Source = "heart.png";
            lifeImage.Aspect = Aspect.AspectFit;
            Grid.SetColumn(lifeImage, i);//sets the column of the life image to the current index
            Lives.Children.Add(lifeImage);//adds the life image to the lives stack layout

        }

    }

    //lose life method
    private void LoseLife()
    {
        livesRemaining--;//subtracts one from the lives remaining
        UpdateLives();//updates the lives stack layout
        if (livesRemaining <= 0)
            GameOver();

        else
            ResetBall();

    }

    //reset ball method
    private void ResetBall()
    {
        //resets the ball the the center of the screen
        ball_x = 0.5;
        ball_y = 0.5;
        ball_speedx = 0.000;
        ball_speedy = 0.005;

        //makes sure the ball stays consistant with the screen size
        double ballSize = Math.Min(GameArea.Width, GameArea.Height) * 0.025;
        AbsoluteLayout.SetLayoutBounds(PinBall, new Rect(ball_x, ball_y, ballSize, ballSize));
    }

    //Timer
    private void UpdateTimer()
    {
        elapsedSeconds = (int)gameTimer.Elapsed.TotalSeconds;//sets to the total secs that elapsed

        TimerScreen.Text = gameTimer.Elapsed.ToString(@"mm\:ss");//was confused on how to work this and found this format from
                                                                //https://stackoverflow.com/questions/28651454/formatting-a-timer-to-mmss-from-seconds
                                                                //it makes the label show the time in minutes and seconds
    }

    private void CheckWin()
    {
        if (Bricks.Count == 0)
        {
            gameRunning = false;

            gameTimer.Stop();

            int timeBonus = Math.Max(0, 1000 - elapsedSeconds * 10);//bonus points for finnishing the level befor the timer
                                                                    //0 to 1000 seconds gives a bonus of 10 points per second left
            int livesbonuse = livesRemaining * 250;//bonus points for remaining lives

            score += timeBonus + livesbonuse;//adds the bonus points to the score

            ScoreScreen.Text = "Score: " + score;

            GameArea.IsVisible = false;

            CountDown.Text = "Level Complete! les go!!";
            CountDown.IsVisible = true;
        }
    }


    private Color GetColor(String colour)
    {
        int index = ColourOption.IndexOf(colour);

        if (index == -1)
        {
            return Colors.White;
        }

        return ColourValues[index];
    }
    private void ApplySettings()
    {
        String paddle = Preferences.Get("PaddleColour", "White");
        String ball = Preferences.Get("BallColour", "Pink");
        String brick = Preferences.Get("BrickColour", "Red");

        Paddle.Color = GetColor(paddle);
        PinBall.Color = GetColor(ball);
        brickColour = GetColor(brick);

        String difficulty = Preferences.Get("Difficulty", "Medium");

        switch (difficulty)
        {
            case "Easy":
                maxLives = 5;
                break;

            case "Medium":
                maxLives = 3;
                break;

            case "Hard":
                maxLives = 1;
                break;
                
        }
    }













    //back button that goes back to the main menu

    private async void Back_Game(object sender, EventArgs e)
    {
        gameRunning = false;
        await Shell.Current.GoToAsync("..");
        


    }
    private async void Start_Game_Click(object sender,EventArgs e)
    {

        await Count_down();
    }
}