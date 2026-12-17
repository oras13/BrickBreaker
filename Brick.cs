using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    internal class Brick
    {

        //variables to hold the brick's position and size
        public double brickX { get; set; }
        public double brickY { get; set; }
        public double brickWidth { get; set; }
        public double brickHeight { get; set; }
        //game info, default hit points and score awarded 
        public int hp { get; set; } = 1;
        public int points { get; set; } = 10;

        //constructor of brick object, takes in position and size parameters
        public Brick(float x, float y, float width, float height)
        {
            brickX = x;
            brickY = y;
            brickWidth = width;
            brickHeight = height;
        }
    }
}
