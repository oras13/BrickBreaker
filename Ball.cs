using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    public class Ball : GameObject
    {
        //variables for ball: radius and speed in x and y directions
        public double ballRadius { get; set; } = 10;
        public double ballSpeedX { get; set; } = 240;
        public double ballSpeedY { get; set; } = -240;
        public bool ballMoving = false;
        private Random random = new Random();
        public int direction;

        //constructor to initialize the ball's position
        public Ball(double startX, double startY, bool ballMoving)
        {
            X = startX;
            Y = startY;
            this.ballMoving = ballMoving;
        }

        //move the ball based on its speed and the elapsed time, higher time, higher distance. called once per tick in the game loop
        public void moveBall(double deltaTime)
        {
            if (!ballMoving)
            {
                return; // Do not move the ball if it's not moving
            }else
            {
                X += ballSpeedX * deltaTime;
                Y += ballSpeedY * deltaTime;
            }
            
        }

        //checks if the ball has hit the walls of the game area and bounces it back by reversing its speed in the appropriate direction
        public void bounceWalls(double gameAreaWidth)
        {
            if (X - ballRadius <= 0)
            {
                ballSpeedX = Math.Abs(ballSpeedX);
            } else if(X + ballRadius >= gameAreaWidth)
            {
                ballSpeedX = -Math.Abs(ballSpeedX);
            }

            if (Y - ballRadius <= 0)
            {
                ballSpeedY = Math.Abs(ballSpeedY);
            }
            
        }

        //cgecks if the ball has hit the paddle and bounces it back by reversing its speed in the appropriate direction, also adjusts the angle of the bounce based on where it hit the paddle
        public void bouncePaddle(Paddle paddle)
        {
            if (Y + ballRadius >= paddle.Y && Y - ballRadius <= paddle.Y + paddle.paddleHeight &&
                X + ballRadius >= paddle.X && X - ballRadius <= paddle.X + paddle.paddleWidth)
            {
                // Reverse the Y speed to bounce the ball
                ballSpeedY = -ballSpeedY;

                // Adjust the X speed based on where the ball hit the paddle
                double hitPosition = (X - paddle.X) / paddle.paddleWidth; // 0.0 (left) to 1.0 (right)
                double angle = (hitPosition - 0.5) * Math.PI / 3; // Convert to angle between -30 and 30 degrees
                double speed = Math.Sqrt(ballSpeedX * ballSpeedX + ballSpeedY * ballSpeedY);
                ballSpeedX = speed * Math.Sin(angle);
                ballSpeedY = -speed * Math.Cos(angle);
            }
        }

        public bool bounceBrick(Brick brick)
        {
            //checks the position of the ball, if it intersects with the position of a brick, it changes the direction of the ball, main page code handles the actual break
            if (Y + ballRadius >= brick.Y && Y - ballRadius <= brick.Y + brick.brickHeight &&
                X + ballRadius >= brick.X && X - ballRadius <= brick.X + brick.brickWidth)
            {
                // Determine the side of collision
                double overlapLeft = (X + ballRadius) - brick.X;
                double overlapRight = (brick.X + brick.brickWidth) - (X - ballRadius);
                double overlapTop = (Y + ballRadius) - brick.Y;
                double overlapBottom = (brick.Y + brick.brickHeight) - (Y - ballRadius);
                bool fromLeft = overlapLeft < overlapRight;
                bool fromTop = overlapTop < overlapBottom;
                double minOverlapX = fromLeft ? overlapLeft : overlapRight;
                double minOverlapY = fromTop ? overlapTop : overlapBottom;
                if (minOverlapX < minOverlapY)
                {
                    // Bounce horizontally
                    ballSpeedX = -ballSpeedX;
                }
                else
                {
                    // Bounce vertically
                    ballSpeedY = -ballSpeedY;
                }
                brick.hp--; // Decrease the hit points of the brick
                return true; // Ball hit the brick
            }

            return false;
        }

        //checks if the ball fell off :( if it fell off, return true, else returns false. main page code handles lives
        public bool ballFellOff(double screenHeight)
        {
            if (Y - ballRadius >= screenHeight)
            {
                return true;
            }

            return false;
        }

        //resets ball to original position and speed, called when the ball falls below the paddle and at start of game
        public async Task resetBall(double startX, double startY)
        {
            X = startX;
            Y = startY;
            ballSpeedY = 0;
            ballSpeedX = 0;
            await Task.Delay(500);
            ballSpeedX = 240;
            direction = random.Next(0, 1);
            switch (direction)
            {
                case 0:
                    ballSpeedY = 240;
                    break;
                case 1:
                    ballSpeedY = -240;
                    break;
                default:
                    ballSpeedY = 240;
                    break;
            }
        }
    }

}
