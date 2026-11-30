using System;
using System.Collections.Generic;
using System.Text;

namespace BrickBreaker
{
    internal class Ball
    {
        int ballRadius;
        int[] position = new int[2];

        public Ball(int ballRadius, int[] position)
        {
            this.ballRadius = ballRadius;
            this.position[0] = position[0];
            this.position[1] = position[1];
        }

    }

}
