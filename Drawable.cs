namespace BrickBreaker
{
    public class Drawable : IDrawable
    {

        public MainPage currentGame;

        public Drawable(MainPage game)
        {
            currentGame = game;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            //background color of the game area
            canvas.FillColor = Colors.Black;
            canvas.FillRectangle(dirtyRect);

            //bricks
            canvas.FillColor = Colors.Red;
            foreach (var brick in currentGame.bricks)
            {
                if (brick.X >= 0 && brick.Y >= 0) // Check if the brick is not null
                {
                    canvas.FillRectangle((float)brick.X, (float)brick.Y, (float)brick.brickWidth, (float)brick.brickHeight);
                }
            }

            //BALL
            canvas.FillColor = Colors.Coral;
            canvas.FillCircle((float)currentGame.ball.X, (float)currentGame.ball.Y, (float)currentGame.ball.ballRadius);

            //paddle
            canvas.FillColor = Colors.Green;
            canvas.FillRectangle((float)currentGame.paddle.X, (float)currentGame.paddle.Y, (float)currentGame.paddle.paddleWidth, (float)currentGame.paddle.paddleHeight);
        }

        public void RemoveBrick(Brick brick)
        {
            currentGame.bricks.Remove(brick);
        }
    }
}
