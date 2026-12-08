using Microsoft.Maui.Layouts;

namespace BrickBreaker

{
    public partial class MainPage : ContentPage
    {
        private double ballx = 0, bally = 0;
        private double velocityx = 4, velocityy = -4;
        private const double BallSize = 20;
        private bool gamePlaying = false;
        private bool ballMoving = false;
        private int score = 0;
        private double timePassed = 0;
        private int bestScore = 0;
        private int[] position = [0, 0];
        private double brickPadding = 5;

        //timer utility
        private IDispatcherTimer gameTimer = null!;
        private Border brick;
        private readonly List<Brick> bricks = new();

        public MainPage()
        {
            InitializeComponent();

            //initialize the timer
            InitializeTimer();

        }

        //initialize timer method 
        private void InitializeTimer()
        {
            gameTimer = Dispatcher.CreateTimer();
            gameTimer.Interval = TimeSpan.FromMicroseconds(16);
            gameTimer.Tick += TimerTick;

        }

        private async void StartButton_Clicked(object sender, EventArgs e)
        {
            await GameStart();
        }

        public async Task GameStart()
        {
            gamePlaying = true;

            timePassed = 0;
            ScoreLabel.Text = $"Score: {score}";
            TimeLabel.Text = $"Time: {timePassed}";

            InitializeTimer();
            gameTimer?.Start();

            await BuildBricks();
            GameArea.IsVisible = true;
            StartButton.IsVisible = false;
        }

        

        private async Task BuildBricks()
        {
            int columns = 7, rows = 4;
            double padding = 5;

            //clears the existing board
            foreach (var brick in bricks) if (brick.View is var v) GameArea.Children.Remove(v);
                GameArea.Children.Clear();
                bricks.Clear();

            //get parameters for the game area
            double gameWidth = GameArea.Width;
            double gameHight = GameArea.Height;
            double brickWidth = (gameWidth - padding * (columns + 1));
            double brickHeight = (gameHight - padding * (rows + 1));

            if (gameWidth <= 0 || gameHight <= 0)
            {
                return;
            }

            for (double row = 0; row < rows; row++)
            {
                for (double col = 0; col < columns; col++)
                {
                    GameArea.Add(brick = new Border
                    {
                        BackgroundColor = Colors.DeepPink,
                        Padding = 0,
                        HeightRequest = brickHeight,
                        WidthRequest = brickWidth
                    });

                    GameArea.Children.Add(brick);
                    bricks.Add(new Brick { View = brick });
                }
            }
        }

        private void TimerTick(object sender, EventArgs e)
        {
            timePassed += timePassed * 0.001;

            TimeLabel.Text = $"Time: {timePassed}";

        }

        public async void GameLoop()
        {

        }

        public async Task UpdateGamestate()
        {

        }

        public async Task MoveBalls()
        {

        }

        public async Task DrawUI()
        {
            
        }

        

        public async Task CheckCollisions()
        {

        }

        public async Task UpdateScore()
        {

        }
    }
}
