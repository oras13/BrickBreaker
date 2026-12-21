using Microsoft.Maui.Layouts;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BrickBreaker

{
    public partial class MainPage : ContentPage
    {
        //utility variables for the game, time passed and best score loaded from file (to be implemented)
        public static int score = 0;
        public int players;
        public static double timePassed = 0;
        private int bestScore = 0;
        private Drawable drawable;
        private Random random = new Random(4);

        public int lives { get; set; } = 3;
<<<<<<< HEAD
=======
        public bool[] levelCleared { get; set; } = { false, false, false };
>>>>>>> test
        public int currentLevel { get; set; } = 0;
        public bool isGameOver { get; set; } = false;
        public bool levelWon { get; set; } = false;

        //game objects, ball, bricks and paddle, implemented from interface CurrentGame
        public List<Brick> bricks = new List<Brick>();
        public Paddle paddle = new Paddle(0, 0);
<<<<<<< HEAD
        public Ball ball = new Ball(200, 400);
        public Record record = new Record(0, "");
=======
        public List<Ball> balls = new List<Ball>();
        public int ballCount = 1;
>>>>>>> test

        //timer utility, stopwatch to measure elapsed time
        public readonly IDispatcherTimer gameTimer;
        public readonly Stopwatch stopwatch = new Stopwatch();

        

        public MainPage()
        {
            InitializeComponent();

            //declare timer
            gameTimer = Dispatcher.CreateTimer();

            //load preferences
            LoadPreferences();
            
            //level select 
            LevelSelect();
        }

        public void LoadPreferences()
        {
            bestScore = Preferences.Default.Get("BestScore", 0);
            players = Preferences.Default.Get("Players", 0);
        }

        public void LevelSelect()
        {
            GameArea.IsEnabled = false;
            GameOverBorder.IsVisible = false;
            LevelFinishBorder.IsVisible = false;
            ButtonGrid.IsVisible = true;
            Level1Button.IsEnabled = true;
            Level1Button.IsVisible = true; // Disable the start button after starting the game
            Level2Button.IsEnabled = true;
            Level2Button.IsVisible = true;
            Level3Button.IsEnabled = true;
            Level3Button.IsVisible = true;

        }

        public async void OnStartButtonClicked(object sender, EventArgs e)
        {

            Button btn = (Button)sender;

            if (btn.Text == "Level 1")
            {
                currentLevel = 1;
            }else if (btn.Text == "Level 2")
            {
                currentLevel = 2;
            }else if (btn.Text == "Level 3")
            {
                currentLevel = 3;
            }
            //drawable object to handle the drawing of the game objects, takes in the current game as a parameter
            drawable = new Drawable(this);

            //sets the drawable object to the graphics view, which will call the Draw method of the drawable object to draw the game objects
            GameArea.Drawable = drawable;

            //starts the game, disables the start button and makes it invisible
            Level1Button.IsEnabled = false; 
            Level1Button.IsVisible = false; // Disable the start button after starting the game
            Level2Button.IsEnabled = false;
            Level2Button.IsVisible = false;
            Level3Button.IsEnabled = false;
            Level3Button.IsVisible = false;
            ButtonGrid.IsVisible = false;
            GameArea.IsEnabled = true;
            GameArea.IsVisible = true;
            StartGame();
            //call timer method to start the game loop
            Timer();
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
            LayBricks(GameArea.Height, GameArea.Width, currentLevel);
            balls.Add(new Ball(200, 400, true));
            paddle.X = GameArea.Width / 2 - paddle.paddleWidth / 2;
            paddle.Y = GameArea.Height - paddle.paddleHeight - 40;
            
            for (int i = 0; i < balls.Count;  ++i)
            {
                await balls[i].resetBall(paddle.X + paddle.paddleWidth / 2, paddle.Y - 30);
            }
        }

        //on tick game updater
        private async void OnGameTick(object sender, EventArgs e)
        {
            double deltaTime = stopwatch.Elapsed.TotalSeconds;
            stopwatch.Restart();
            timePassed += deltaTime;
            TimeLabel.Text = $"Time: {timePassed:F0}s";

            if (GameArea.Width <= 0 || GameArea.Height <= 0)
            {
                return; //skip update if game area dimensions are not valid
            }

            //update the game state, stop timer and stopwatch 
            if (isGameOver)
            {
                gameTimer?.Stop();
                return;
            }

            //sets the paddle's position to be at the bottom of the game area, and ensures it doesn't go outside the game area
            paddle.Y = GameArea.Height - paddle.paddleHeight - 40;
            paddle.holdInArea(GameArea.Width);

            //starts move balls method 
            for (int i = 0; i < balls.Count; i++)
            {
                balls[i].moveBall(deltaTime);
                //handles the result of the ball falling off (:( ), updates lives and sets game over state when lives hit 0
                if (balls[i].ballFellOff(GameArea.Height))
                {
                    ballCount--;
                    OnFellOff();
                }
                balls[i].bounceWalls(GameArea.Width);
                balls[i].bouncePaddle(paddle);
            }            

            //checks if ball is hitting a brick
            List<Ball> ballsToAdd = new List<Ball>();
            for (int i = bricks.Count - 1; i >= 0; i--)
            {
                for (int j = 0; j < balls.Count; j++) 
                {
                    if (balls[j].bounceBrick(bricks[i]))
                    {
                        if (bricks[i].hp == 0)
                        {
                            bricks[i].hp--; // Decrease the hit points of the brick
                            drawable.RemoveBrick(bricks[i]);
                            bricks.RemoveAt(i);
                            score++;
                            ScoreLabel.Text = $"Score: {score}";
                            if (bricks[i].hasBuff == true)
                            {
                                string buff = bricks[i].setBuff();
                                if (buff == "extraLife")
                                {
                                    lives++;
                                }
                                else if (buff == "extraBall")
                                {
                                    ballCount++;
                                    ballsToAdd.Add(new Ball(paddle.X + paddle.paddleWidth / 2, 400, true));
                                }
                            }
                            if (bricks.Count == 0)
                            {
                                levelWon = true;
                            }
                        }
                    }
                }

            }
            balls.AddRange(ballsToAdd);

            if (levelWon == true)
            {
                await Task.Delay(500); //small delay to not just end the level as soon as you get in the game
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
            if (balls.Count > 1)
            {
                balls.Remove(balls[0]);
            }
            if (balls.Count == 0)
            {
                lives--;
            }
            LivesLabel.Text = $"Lives: {lives}";
            if (lives <= 0)
            {
                isGameOver = true;
                GameOver();
            }
            else
            {
                foreach (var ball in balls)
                {
                    await ball.resetBall(paddle.X + paddle.paddleWidth / 2, paddle.Y - 30);
                }
            }
        }

        public void LayBricks(double height, double width, int level)
        {   
            //builds the bricks for the current level, called at start of game
            int count = 0;
            double brickWidth = 150;
            double brickHeight = 20;
            double spacing = 5;
            double top = 50; // Starting Y position for the first row of bricks
            double bottom = 0; // Ending Y position for the last row of bricks

            switch (level)
            {
                case 1:
                    bottom = height -(height * 0.8);
                    break;
                case 2:
                    bottom = height - (height * 0.6);
                    break;
                case 3:
                    bottom = height - (height * 0.4);
                    break;
                default:
                    bottom = 0;
                    break;
            }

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
            record.levelComplete[currentLevel] = true;

            //stops the game and timer
            isGameOver = true;
            gameTimer?.Stop();
            stopwatch?.Stop();

            switch (currentLevel)
            {
                case 1:
                    levelCleared[0] = true;
                    break;
                case 2:
                    levelCleared[1] = true;
                    break;
                case 3:
                    levelCleared[2] = true; 
                    break;
            }

<<<<<<< HEAD
        public void OnNextLevelButtonClicked(object sender, EventArgs e)
        {
            if (score > bestScore)
            {
                Preferences.Default.Set("BestScore", score);
            }
            if (record.levelComplete[0] = true && record.levelComplete[1] == true && record.levelComplete[2] == true)
=======
            if (levelCleared[0] == true && levelCleared[1] == true && levelCleared[2] == true)
>>>>>>> test
            {
                GameFinished();
            }else
            {
                LevelSelect();
            }
        }

        public void OnNextLevelButtonClicked(object sender, EventArgs e)
        {
            LevelSelect();
        }

        public void GameOver()
        {
            //make game area invisible and game over message visible
            if (score > bestScore)
            {
                bestScore = score;
            }
            score = 0;
            balls.Clear();
            bricks.Clear();
            GameArea.IsVisible = false;
            GameOverBorder.IsEnabled = true;
            GameOverBorder.IsVisible = true;
            TryAgainButton.IsEnabled = true;
            LevelSelectButton.IsEnabled = true;
            isGameOver = true;
<<<<<<< HEAD
            players++;
            Preferences.Default.Set("Players", players);
            gameTimer?.Stop();
=======
>>>>>>> test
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

        private void LevelSelectButtonClicked(object sender, EventArgs e)
        {
            LevelSelect();
        }

        private void GameFinished()
        {
            if (score > bestScore)
            {
                bestScore = score;
            }
            GameFinishedBorder.IsVisible = true;
        }

        private void SaveButtonClicked(object sender, EventArgs e)
        {
            record.timeInSeconds = timePassed;
            record.name = NameField.Text;
            record.bestScore = score;
            record.id = players;

            string json = JsonSerializer.Serialize(record);
            string fileName = "Records.json";
            File.WriteAllText(fileName, json);

        }
    }
}
