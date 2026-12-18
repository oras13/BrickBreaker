namespace BrickBreaker
{
    internal interface ICurrentGame
    {
        public bool isGameOver { get; set; }
        public int level { get; set; }
        public int lives { get; set; }
        public int Score { get; set; }

        void BuildBricksLv2();
        void BuildBricksLv3();
        void LayBricks();
    }
}