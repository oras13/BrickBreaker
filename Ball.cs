using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    public class Ball
    {
        public double ballX { get; set; }
        public double ballY { get; set; }
        public double ballRadius { get; set; } = 10;
        public double ballSpeedX { get; set; } = 240;
        public double ballSpeedY { get; set; } = -240;

        //constructor to initialize the ball's position
        public Ball(double startX, double startY)
        {
            ballX = startX;
            ballY = startY;
        }

        //move the ball based on its speed and the elapsed time, higher time, higher distance. called once per tick in the game loop
        public void moveBall(double deltaTime)
        {
            ballX += ballSpeedX * deltaTime;
            ballY += ballSpeedY * deltaTime;
        }

        //checks if the ball has hit the walls of the game area and bounces it back by reversing its speed in the appropriate direction
        public void bounceWalls(double gameAreaWidth, double gameAreaHeight)
        {
            if (ballX - ballRadius < 0 || ballX + ballRadius > gameAreaWidth)
            {
                ballSpeedX = -ballSpeedX;
            }
            if (ballY - ballRadius < 0 || ballY + ballRadius > gameAreaHeight)
            {
                ballSpeedY = -ballSpeedY;
            }
        }

        //cgecks if the ball has hit the paddle and bounces it back by reversing its speed in the appropriate direction, also adjusts the angle of the bounce based on where it hit the paddle
        public void bouncePaddle(Paddle paddle)
        {
            if (ballY + ballRadius >= paddle.paddleY && ballY - ballRadius <= paddle.paddleY + paddle.paddleHeight &&
                ballX + ballRadius >= paddle.paddleX && ballX - ballRadius <= paddle.paddleX + paddle.paddleWidth)
            {
                // Reverse the Y speed to bounce the ball
                ballSpeedY = -ballSpeedY;

                // Adjust the X speed based on where the ball hit the paddle
                double hitPosition = (ballX - paddle.paddleX) / paddle.paddleWidth; // 0.0 (left) to 1.0 (right)
                double angle = (hitPosition - 0.5) * Math.PI / 3; // Convert to angle between -30 and 30 degrees
                double speed = Math.Sqrt(ballSpeedX * ballSpeedX + ballSpeedY * ballSpeedY);
                ballSpeedX = speed * Math.Sin(angle);
                ballSpeedY = -speed * Math.Cos(angle);
            }
        }

        //resets ball to original position and speed, called when the ball falls below the paddle and at start of game
        public void resetBall(double startX, double startY)
        {
            ballX = startX;
            ballY = startY;
            ballSpeedX = 240;
            ballSpeedY = -240;
        }
    }

}
