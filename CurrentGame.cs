using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    //handles current game state, including the ball, paddle, bricks, score, lives and time elapsed
    class CurrentGame
    {
        //variables to hold the current score, lives and time elapsed, level and game over state
        public int score { get; set; } = 0;
        public int lives { get; set; } = 3;
        public int level { get; set; } = 1;
        public bool isGameOver { get; set; } = false;

        //game objects, ball, bricks and paddle
        public readonly Ball ball = new Ball(200, 400);
        public readonly Paddle paddle = new Paddle(0, 0);
        public List<Brick> bricks = new();

        //start game by laying bricks
        public CurrentGame()
        {
            LayBricks();
        }

        public void LayBricks()
        {
            //builds the bricks for the current level, called at start of game and when level is completed
            bricks.Clear();
            int rows = 5;
            int cols = 10;
            double brickWidth = 50;
            double brickHeight = 20;
            double spacing = 5;
            double top = 50; // Starting Y position for the first row of bricks

            //construction for loop
            for (int row = 0; row < rows; row++)
            {
                double y = top + row * (brickHeight + spacing);

                for (int col = 0; col < cols; col++)
                {
                    double x = col * (brickWidth + spacing);
                    bricks.Add(new Brick(x, y, brickWidth, brickHeight));
                }
            }
        }

        public void BuildBricksLv2()
        {
            //builds the bricks for the current level, called at start of game and when level is completed
            bricks.Clear();
            int rows = 10;
            int cols = 10;
            double brickWidth = 50;
            double brickHeight = 20;
            double spacing = 5;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    double x = col * (brickWidth + spacing);
                    double y = row * (brickHeight + spacing);
                    bricks.Add(new Brick(x, y, brickWidth, brickHeight));
                }
            }
        }

        public void BuildBricksLv3()
        {
            //builds the bricks for the current level, called at start of game and when level is completed
            bricks.Clear();
            int rows = 20;
            int cols = 10;
            double brickWidth = 50;
            double brickHeight = 20;
            double spacing = 5;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    double x = col * (brickWidth + spacing);
                    double y = row * (brickHeight + spacing);
                    bricks.Add(new Brick(x, y, brickWidth, brickHeight));
                }
            }
        }
    }
}
