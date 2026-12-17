using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    class Drawable : IDrawable
    {
        public CurrentGame currentGame { get; set; }

        public Drawable(CurrentGame game)
        {
            currentGame = game;
        }
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Colors.PeachPuff;
            canvas.FillRectangle(dirtyRect);

            canvas.FillColor = Colors.Purple;

            foreach (var brick in currentGame.bricks)
            {
                canvas.FillRectangle((float)brick.X, (float)brick.Y, (float)brick.brickWidth, (float)brick.brickHeight);
            }

            canvas.FillColor = Colors.Red;
            canvas.FillCircle((float)currentGame.ball.X, (float)currentGame.ball.Y, (float)currentGame.ball.ballRadius);
            canvas.FillRectangle((float)currentGame.paddle.X, (float)currentGame.paddle.Y, (float)currentGame.paddle.paddleWidth, (float)currentGame.paddle.paddleHeight);
        }
    }
}
