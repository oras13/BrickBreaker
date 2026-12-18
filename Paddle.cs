using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    public class Paddle : GameObject
    {
        //variables of paddle object, position and size
        public double paddleWidth { get; set; }
        public double paddleHeight { get; set; }

        //constructor to initialize the paddle's position and size, called at start of game
        public Paddle(double startX, double startY, double width = 100 , double height = 20)
        {
            X = startX;
            Y = startY;
            paddleWidth = width;
            paddleHeight = height;
        }

        //prevent the paddle from going outside the game area
        public void holdInArea(double gameAreaWidth)
        {
            if (X < 0)
            {
                X = 0;
            }
            else if (X + paddleWidth > gameAreaWidth)
            {
                X = gameAreaWidth - paddleWidth;
            }
        }

        public void movePaddle(double touchX, double screenWidth)
        {
            X = touchX - paddleWidth / 2;
            holdInArea(screenWidth);
        }
    }
}
