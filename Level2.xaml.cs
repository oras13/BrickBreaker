using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace BrickBreaker
{
    public partial class Level2 : ContentPage
    {
        private int score = 0;
        private double timePassed = 0;
        private int bestScore = 0;
        private Drawable drawable;
        private Random random = new Random(4);

        public int lives { get; set; } = 3;
        public int currentLevel { get; set; } = 0;
        public bool isGameOver { get; set; } = false;

        //game objects, ball, bricks and paddle, implemented from interface CurrentGame
        public List<Brick> bricks = new List<Brick>();
        public Paddle paddle = new Paddle(0, 0);
        public Ball ball = new Ball(200, 400);


        //timer utility, stopwatch to measure elapsed time
        public readonly IDispatcherTimer gameTimer;
        public readonly Stopwatch stopwatch = new Stopwatch();

        public Level2()
        {
            InitializeComponent();

            //declare timer
            gameTimer = Dispatcher.CreateTimer();
        }

        //start button pressed method
        public async void OnStartButtonClicked(object sender, EventArgs e)
        {
            //drawable object to handle the drawing of the game objects, takes in the current game as a parameter
            drawable = new Drawable(this);

            //sets the drawable object to the graphics view, which will call the Draw method of the drawable object to draw the game objects
            Level2Area.Drawable = drawable;

            //starts the game, disables the start button and makes it invisible
            StartGame();
            Timer();
            StartButton.IsEnabled = false;
            StartButton.IsVisible = false; // Disable the start button after starting the game

            //call timer method to start the game loop
        }

        //timer method
        public void Timer()
        {
            //initialize the timer
            gameTimer.Interval = TimeSpan.FromMilliseconds(16); // roughly 60 FPS
            gameTimer.Tick += OnGameTick;
            stopwatch.Start();
            gameTimer.Start();
        }

        //start game method called by start button
        public async Task StartGame()
        {
            isGameOver = false;
            //reset lives cause i dont want to be annoying lmaoo
            lives = 3;
            //score carries over from the first level
            score = MainPage.score;
            timePassed = MainPage.timePassed;
            LayBricksLV2(Level2Area.Height, Level2Area.Width);
            ball.ballMoving = true;
            paddle.X = Level2Area.Width / 2 - paddle.paddleWidth / 2;
            paddle.Y = Level2Area.Height - paddle.paddleHeight - 40;
            await ball.resetBall(paddle.X + paddle.paddleWidth / 2, paddle.Y - 30);
        }

        private async void OnGameTick(object sender, EventArgs e)
        {
            double deltaTime = stopwatch.Elapsed.TotalSeconds;
            stopwatch.Restart();
            timePassed += deltaTime;
            TimeLabel.Text = $"Time : {timePassed:F0}s";

            if (Level2Area.Width <= 0 || Level2Area.Height <= 0)
            {
                return; //breaks if area not valid
            }

            //update game state , stop timer and stopwatch on game over 
            if (isGameOver)
            {
                gameTimer?.Stop();
                stopwatch?.Stop();
                return;
            }

            //sets paddle position to be at bottom of game area and ensures it does not leave it
            paddle.Y = Level2Area.Height - paddle.paddleHeight - 40;
            paddle.holdInArea(Level2Area.Width);

            //starts move ball method
            ball.moveBall(deltaTime);

            //handles the result of the ball falling off (sadge) update lives and sets game over state if lives are 0
            if (ball.ballFellOff(Level2Area.Height))
            {
                lives--;
                OnFellOff();
            }

            //bounce off wall
            ball.bounceWalls(Level2Area.Width);
            ball.bouncePaddle(paddle);

            //checks if ball hits brick
            for(int i = 0; i < bricks.Count; i++)
            {
                if (ball.bounceBrick(bricks[i]))
                {
                    if (bricks[i].hp == 0)
                    {
                        drawable.RemoveBrick(bricks[i]);
                        score++;
                        ScoreLabel.Text = $"Score: {score}";
                    }
                }
            }

            //calls finish level when bricks cleared
            if (bricks.Count == 0)
            {
                await Task.Delay(500);
                LevelFinish();
            }

            Level2Area.Invalidate();
        }

        public void OnTouch(object sender, TouchEventArgs e)
        {
            float touchX = e.Touches[0].X;
            paddle.movePaddle(touchX, (float)Level2Area.Width);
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

        //lay the bricks for the second level, taking 40% of the window space allocated
        public void LayBricksLV2(double height, double width)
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

        //method called when all bricks are cleared 
        public void LevelFinish()
        {
            //makes the game area invisible, ups the level count, turns on the end game message
            Level2Area.IsVisible = false;
            LevelFinishBorder.IsVisible = true;
            currentLevel++;

            //stops the game and timer
            gameTimer?.Stop();
            stopwatch?.Stop();

            // REPLACE WITH NEXT LEVEL 
        }

        public void OnNextLevelButtonClicked(object sender, EventArgs e)
        {
            LevelFinishBorder.IsVisible = false;
            Level2Area.IsVisible = true;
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
            Level2Area.IsVisible = false;
            GameOverBorder.IsVisible = true;
            isGameOver = true;
            gameTimer?.Stop();
            stopwatch.Stop();
        }

        public async void OnTryAgainButtonClicked(object sender, EventArgs e)
        {
            //makes the game over message invisible, resets the score for the new game
            GameOverBorder.IsVisible = false;
            Level2Area.IsVisible = true;
            isGameOver = false;
            score = 0;
            //drawable object to handle the drawing of the game objects, takes in the current game as a parameter
            drawable = new Drawable(this);

            //sets the drawable object to the graphics view, which will call the Draw method of the drawable object to draw the game objects
            Level2Area.Drawable = drawable;

            //start game and timer again
            StartGame();
            Timer();
        }
    }
}
