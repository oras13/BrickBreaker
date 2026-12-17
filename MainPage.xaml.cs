using Microsoft.Maui.Layouts;
using System.Diagnostics;

namespace BrickBreaker

{
    public partial class MainPage : ContentPage
    {
        //utility variables for the game, whether the game is playing, if ball is moving, score and time passed, best score
        private bool gamePlaying = false;
        private bool ballMoving = false;
        private int score = 0;
        private double timePassed = 0;
        private int bestScore = 0;
        private Drawable drawable;
        private CurrentGame currentGame = new CurrentGame();
        //timer utility, stopwatch to measure elapsed time
        private readonly IDispatcherTimer gameTimer;
        private readonly Stopwatch stopwatch = new Stopwatch();
        
        

        public MainPage()
        {
            InitializeComponent();

            drawable = new Drawable(currentGame);

            GameArea.Drawable = drawable;

            //initialize the timer
            gameTimer = Dispatcher.CreateTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(16); // roughly 60 FPS
            gameTimer.Tick += OnGameTick;
            stopwatch.Start();
            gameTimer.Start();
        }

        //initialize timer method 
        private void OnGameTick(object sender, EventArgs e)
        {
            double deltaTime = stopwatch.Elapsed.TotalSeconds;
            stopwatch.Restart();

            if (deltaTime >= 0.1) // Cap deltaTime to avoid large jumps
            {
                deltaTime = 0.1;
            }

            if (GameArea.Width <= 0 || GameArea.Height <= 0)
            {
                return; // Skip update if game area dimensions are not valid
            }

            // Update the game state, stop timer and stopwatch 
            if (currentGame.isGameOver)
            {
                gameTimer?.Stop();
                stopwatch.Stop();
                return;
            }

            //sets the paddle's position to be at the bottom of the game area, and ensures it doesn't go outside the game area
            currentGame.paddle.Y = GameArea.Height - currentGame.paddle.paddleHeight - 10;
            currentGame.paddle.holdInArea(GameArea.Width);

            //starts move ball method 
            currentGame.ball.moveBall(deltaTime);

            //handles the result of the ball falling off (:( ), updates lives and sets game over state when lives hit 0
            if (currentGame.ball.ballFellOff(GameArea.Height))
            {
                currentGame.lives--;
                if (currentGame.lives == 0)
                {
                    currentGame.isGameOver = true;
                } else
                {
                    currentGame.ball.resetBall(currentGame.paddle.X + currentGame.paddle.paddleWidth / 2, currentGame.paddle.Y - 30);
                }
            }

            currentGame.ball.bounceWalls(GameArea.Width, GameArea.Height);
            currentGame.ball.bouncePaddle(currentGame.paddle);

            GameArea.Invalidate();
        }

        public void OnTouch(object sender, TouchEventArgs e)
        {
            double touchX = e.Touches[0].X;
            currentGame.paddle.movePaddle(touchX, GameArea.Width);
        }

    }
}
