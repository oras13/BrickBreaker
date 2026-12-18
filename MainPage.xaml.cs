using Microsoft.Maui.Layouts;
using System.Diagnostics;


namespace BrickBreaker

{
    public partial class MainPage : ContentPage
    {
        //utility variables for the game, time passed and best score loaded from file (to be implemented)
        private int score = 0;
        private double timePassed = 0;
        private int bestScore = 0;
        private Drawable drawable;
        private Random random = new Random(4);

        public int lives { get; set; } = 3;
        public int[] level { get; set; } = { 1, 2, 3 };
        public int currentLevel { get; set; } = 0;
        public bool isGameOver { get; set; } = false;

        //game objects, ball, bricks and paddle, implemented from interface CurrentGame
        public List<Brick> bricks = new List<Brick>();
        public Paddle paddle = new Paddle(0, 0);
        public Ball ball = new Ball(200, 400);
        

        //timer utility, stopwatch to measure elapsed time
        public readonly IDispatcherTimer gameTimer;
        public readonly Stopwatch stopwatch = new Stopwatch();

        

        public MainPage()
        {
            InitializeComponent();

            //declare timer
            gameTimer = Dispatcher.CreateTimer();
        }

        public async void OnStartButtonClicked(object sender, EventArgs e)
        {
            //drawable object to handle the drawing of the game objects, takes in the current game as a parameter
            drawable = new Drawable(this);

            //sets the drawable object to the graphics view, which will call the Draw method of the drawable object to draw the game objects
            GameArea.Drawable = drawable;

            //starts the game, disables the start button and makes it invisible
            StartGame();
            Timer();
            StartButton.IsEnabled = false; 
            StartButton.IsVisible = false; // Disable the start button after starting the game

            //call timer method to start the game loop
        }

        public void Timer()
        {
            //initialize the timer
            gameTimer.Interval = TimeSpan.FromMilliseconds(16); // roughly 60 FPS
            gameTimer.Tick += OnGameTick;
            stopwatch.Start();
            gameTimer.Start();
        }

        public async Task StartGame()
        {
            //reset game variables and start the game
            isGameOver = false;
            lives = 3;
            score = 0;
            timePassed = 0;
            switch(currentLevel)
            {
                case 0:
                    LayBricksLV1(GameArea.Height, GameArea.Width);
                    break;
                case 1:
                    BuildBricksLv2(GameArea.Height, GameArea.Width);
                    break;
                case 2:
                    BuildBricksLv3(GameArea.Height, GameArea.Width);
                    break;
                default:
                    LayBricksLV1(GameArea.Height, GameArea.Width);
                    break;
            }
            ball.ballMoving = true;
            paddle.X = GameArea.Width / 2 - paddle.paddleWidth / 2;
            paddle.Y = GameArea.Height - paddle.paddleHeight - 40;
            await ball.resetBall(paddle.X + paddle.paddleWidth / 2, paddle.Y - 30);
        }

        //initialize timer method 
        private async void OnGameTick(object sender, EventArgs e)
        {
            double deltaTime = stopwatch.Elapsed.TotalSeconds;
            stopwatch.Restart();
            timePassed += deltaTime;
            TimeLabel.Text = $"Time: {timePassed:F0}s";

            if (GameArea.Width <= 0 || GameArea.Height <= 0)
            {
                return; // Skip update if game area dimensions are not valid
            }

            // Update the game state, stop timer and stopwatch 
            if (isGameOver)
            {
                gameTimer?.Stop();
                stopwatch?.Stop();
                return;
            }

            //sets the paddle's position to be at the bottom of the game area, and ensures it doesn't go outside the game area
            paddle.Y = GameArea.Height - paddle.paddleHeight - 40;
            paddle.holdInArea(GameArea.Width);

            //starts move ball method 
            ball.moveBall(deltaTime);

            //handles the result of the ball falling off (:( ), updates lives and sets game over state when lives hit 0
            if (ball.ballFellOff(GameArea.Height))
            {
                lives--;
                OnFellOff();
            }

            ball.bounceWalls(GameArea.Width);
            ball.bouncePaddle(paddle);

            //checks if ball is hitting a brick
            for (int i = 0; i < bricks.Count; i++)
            {
                if (ball.bounceBrick(bricks[i]))
                {
                    if (bricks[i].hp == 0)
                    {
                        drawable.RemoveBrick(bricks[i]);
                        score++;
                        ScoreLabel.Text = $"Score: { score }";
                    }
                }
            }

            if (bricks.Count == 0)
            {
                await Task.Delay(500); // small delay to not just end the level as soon as you get in the game
                LevelFinish();
            }

            GameArea.Invalidate();
        }

        public void OnTouch(object sender, TouchEventArgs e)
        {
            float touchX = e.Touches[0].X;
            paddle.movePaddle(touchX, (float)GameArea.Width);
        }

        public async void OnFellOff()
        {
            LivesLabel.Text = $"Lives: {lives}";
            if (lives <= 0)
            {
                isGameOver = true;
                GameOver();
            }
            else
            {
                await ball.resetBall(paddle.X + paddle.paddleWidth / 2, paddle.Y - 30);
            }
        }

        public void LayBricksLV1(double height, double width)
        {   
            //builds the bricks for the current level, called at start of game
            int count = 0;
            double brickWidth = 50;
            double brickHeight = 20;
            double spacing = 5;
            double top = 50; // Starting Y position for the first row of bricks
            double bottom = height - (height * 0.8); // Ending Y position for the last row of bricks
            double left = 25; // Starting X position 
            double right = width - 25; // Ending X position

            //construction for loop
            for (int row = 0; row < height; row++)
            {
                double y = top + row * (brickHeight + spacing);
                for (int col = 0; col < width; col++)
                {
                    double x = left + col * (brickWidth + spacing);
                    if (x + brickWidth > right || y + brickHeight > bottom) // Check if the brick exceeds the right and bottom boundaries
                    {
                        break; // Exit the inner loop if the brick exceeds the right or bottom boundary
                    }
                    count++;
                    bricks.Add(new Brick(x, y, brickWidth, brickHeight, random.Next(1, 4)));
                    
                }
            }
        }

        public void BuildBricksLv2(double height, double width)
        {
            //builds the bricks for the current level, called at start of game
            int count = 0;
            double brickWidth = 50;
            double brickHeight = 20;
            double spacing = 5;
            double top = 50; // Starting Y position for the first row of bricks
            double bottom = height - (height * 0.6); // Ending Y position for the last row of bricks
            double left = 25; // Starting X position 
            double right = width - 25; // Ending X position

            //construction for loop
            for (int row = 0; row < height; row++)
            {
                double y = top + row * (brickHeight + spacing);
                for (int col = 0; col < width; col++)
                {
                    double x = left + col * (brickWidth + spacing);
                    if (x + brickWidth > right || y + brickHeight > bottom) // Check if the brick exceeds the right and bottom boundaries
                    {
                        break; // Exit the inner loop if the brick exceeds the right or bottom boundary
                    }
                    count++;
                    bricks.Add(new Brick(x, y, brickWidth, brickHeight, random.Next(1, 4)));

                }
            }
        }

        public void BuildBricksLv3(double height, double width)
        {
            //builds the bricks for the current level, called at start of game
            int count = 0;
            double brickWidth = 50;
            double brickHeight = 20;
            double spacing = 5;
            double top = 50; // Starting Y position for the first row of bricks
            double bottom = height - (height * 0.4); // Ending Y position for the last row of bricks
            double left = 25; // Starting X position 
            double right = width - 25; // Ending X position

            //construction for loop
            for (int row = 0; row < height; row++)
            {
                double y = top + row * (brickHeight + spacing);
                for (int col = 0; col < width; col++)
                {
                    double x = left + col * (brickWidth + spacing);
                    if (x + brickWidth > right || y + brickHeight > bottom) // Check if the brick exceeds the right and bottom boundaries
                    {
                        break; // Exit the inner loop if the brick exceeds the right or bottom boundary
                    }
                    count++;
                    bricks.Add(new Brick(x, y, brickWidth, brickHeight, random.Next(1, 4)));

                }
            }
        }

        public void LevelFinish()
        {
            //makes the game area invisible, ups the level count, turns on the end game message
            GameArea.IsVisible = false;
            LevelFinishBorder.IsVisible = true;
            currentLevel++;

            //stops the game and timer
            isGameOver = true;
            gameTimer?.Stop();
            stopwatch?.Stop();

            //if the playes has finished all levels , display a message and disable the next level button, else display the next level button
            if (currentLevel > 3)
            {
                LevelFinishLabel.Text = "Congratulations! You've completed all levels!";
                NextLevelButton.IsVisible = false;
            }
            else
            {
                LevelFinishLabel.Text = $"Level {currentLevel} Complete!";
                NextLevelButton.IsVisible = true;
            }
        }

        public void OnNextLevelButtonClicked(object sender, EventArgs e)
        {
            LevelFinishBorder.IsVisible = false;
            GameArea.IsVisible = true;
            isGameOver = false;
            gameTimer.Start();
            stopwatch.Start();
            if (currentLevel <= 3)
            {
                currentLevel++;
            }
        }

        public void GameOver()
        {
            //make game area invisible and game over message visible
            GameArea.IsVisible = false;
            GameOverBorder.IsVisible = true;
            isGameOver = true;
            gameTimer?.Stop();
            stopwatch.Stop();
        }

        public async void OnTryAgainButtonClicked(object sender, EventArgs e)
        {
            //makes the game over message invisible, resets the score for the new game
            GameOverBorder.IsVisible = false;
            GameArea.IsVisible = true;
            isGameOver = false;
            score = 0;
            //drawable object to handle the drawing of the game objects, takes in the current game as a parameter
            drawable = new Drawable(this);

            //sets the drawable object to the graphics view, which will call the Draw method of the drawable object to draw the game objects
            GameArea.Drawable = drawable;

            //start game and timer again
            StartGame();
            Timer();
        }
    }
}
