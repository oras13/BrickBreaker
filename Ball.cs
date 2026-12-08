using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    internal class Ball
    {
        double ballSize;
        int[] position = new int[2];

        public Ball(double ballSize, int[] position)
        {
            this.ballSize = ballSize;
            this.position[0] = position[0];
            this.position[1] = position[1];
        }

    }

}
