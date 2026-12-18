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

        //constructor of brick object, takes in position and size parameters
        public Brick(double x, double y, double width, double height, int hp)
        {
            X = x;
            Y = y;
            brickWidth = width;
            brickHeight = height;
            this.hp = hp;
        }

    }
}
