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
                    switch(brick.hp)
                    {
                        case 1:
                            canvas.FillColor = Colors.Red;
                            break;
                        case 2:
                            canvas.FillColor = Colors.Orange;
                            break;
                        case 3:
                            canvas.FillColor = Colors.Green;
                            break;
                        default:
                            canvas.FillColor = Colors.Gray; // Default color for unexpected hp values
                            break;
                    }
                    canvas.FillRectangle((float)brick.X, (float)brick.Y, (float)brick.brickWidth, (float)brick.brickHeight);
                }
            }

            //BALL
            canvas.FillColor = Colors.Coral;
            foreach(var ball in currentGame.balls)
            {
                canvas.FillCircle((float)ball.X, (float)ball.Y, (float)ball.ballRadius);
            }

            //paddle
            canvas.FillColor = Colors.Purple;
            canvas.FillRectangle((float)currentGame.paddle.X, (float)currentGame.paddle.Y, (float)currentGame.paddle.paddleWidth, (float)currentGame.paddle.paddleHeight);
        }

        //removes a brick from the canvas
        public void RemoveBrick(Brick brick)
        {
            currentGame.bricks.Remove(brick);
        }

        public void RemoveBall(Ball ball)
        {
            currentGame.balls.Remove(ball);
        }
    }
}
