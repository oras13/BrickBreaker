using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    public class Paddle
    {
        //variables of paddle object, position and size
        public double paddleX { get; set; }
        public double paddleY { get; set; }
        public double paddleWidth { get; set; }
        public double paddleHeight { get; set; }

        //constructor to initialize the paddle's position and size, called at start of game
        public Paddle(double startX, double startY, double width, double height)
        {
            paddleX = startX;
            paddleY = startY;
            paddleWidth = width;
            paddleHeight = height;
        }

        //prevent the paddle from going outside the game area
        public void holdInArea(double gameAreaWidth)
        {
            if (paddleX < 0)
            {
                paddleX = 0;
            }
            else if (paddleX + paddleWidth > gameAreaWidth)
            {
                paddleX = gameAreaWidth - paddleWidth;
            }
        }
    }
}
