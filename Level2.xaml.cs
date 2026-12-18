using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace BrickBreaker
{
    public partial class Level2 : ContentPage
    {
        private int score = 0;
        private double timePassed = 0;
        private int bestScore = 0;
        private Drawable drawable;
        private Random random = new Random(4);

        public int lives { get; set; } = 3;
        public int[] level { get; set; } = { 1, 2, 3 };
        public int currentLevel { get; set; } = 0;
        public bool isGameOver { get; set; } = false;

        //game objects, ball, bricks and paddle, implemented from interface CurrentGame
        public List<Brick> bricks = new List<Brick>();
        public Paddle paddle = new Paddle(0, 0);
        public Ball ball = new Ball(200, 400);


        //timer utility, stopwatch to measure elapsed time
        public readonly IDispatcherTimer gameTimer;
        public readonly Stopwatch stopwatch = new Stopwatch();

        public Level2()
        {
            InitializeComponent();
        }
    }
}
