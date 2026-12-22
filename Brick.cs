namespace BrickBreaker
{
    public class Brick : GameObject
    {

        //variables to hold the brick's position and size
        public double brickWidth { get; set; }
        public double brickHeight { get; set; }
        //game info, default hit points and score awarded 
        public int hp { get; set; } = 1;
        public int points { get; set; } = 10;
        public bool hasBuff { get; set; } = false;
        public string[] buffs { get; set; } = { "extraBall", "extraLife" };
        Random random = new Random();
        //constructor of brick object, takes in position and size parameters
        public Brick(double x, double y, double width, double height, int hp)
        {
            X = x;
            Y = y;
            brickWidth = width;
            brickHeight = height;
            this.hp = hp;
            if (random.Next(1, 3) == 1)
            {
                hasBuff = true;
            }
        }

        public String setBuff()
        {
            if (hasBuff)
            {
                return buffs[random.Next(buffs.Length)];
            }
            return "";
        }

        public bool brickBroken(Ball ball, Brick brick, MainPage game)
        {
            if (ball.bounceBrick(brick))
            {
                if (brick.hp == 0)
                {
                    brick.hp--; // Decrease the hit points of the brick
                    if (brick.hasBuff)
                    {
                        brick.setBuff();
                        switch (brick.setBuff())
                        {
                            case "extraBall":
                                game.balls.Add(ball);
                                break;
                            case "extraLife":
                                game.lives++;
                                break;
                        }
                    }
                }
                return true;
            }
            return false;
        }
    }
}
