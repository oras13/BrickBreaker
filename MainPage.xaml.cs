namespace BrickBreaker

{
    public partial class MainPage : ContentPage
    {
        //constant declaration
        private const int Width = 640;
        private const int Height = 600;
        private const int BallRadius = 10;
        private const int PaddleWidth = 100;
        private const int PaddleHeight = 20;
        private const int PaddleSpeed = 5;
        private const int BallSpeed = 10;

        //variable declaration
        private bool gamePlaying = false;
        private bool ballMoving = false;
        private int score;
        private int timeLeft;
        private int bestScore;
        private int[] position = [0, 0];

        //timer utility
        private IDispatcherTimer gameTimer = null!;

        public MainPage()
        {
            InitializeComponent();

            //initialize the timer 
            InitializeTimer();
            //declare balls
            Ball ball = new Ball(BallRadius, position);
        }

        //initialize timer method 
        private void InitializeTimer()
        {
            gameTimer = Dispatcher.CreateTimer();
            gameTimer.Interval = TimeSpan.FromSeconds(1);
            gameTimer.Tick += TimerTick;
        }

        private void TimerTick(object sender, EventArgs e)
        {
            timeLeft = timeLeft - 1;

        }

        public async void GameLoop()
        {
            await UpdateGamestate();
            await DrawUI();
            await CheckCollisions();
            await UpdateScore();

        }

        public async Task UpdateGamestate()
        {
            //move balls
            await MoveBalls();

        }

        public async Task MoveBalls()
        {
            int velocityx;
            int velocityy;


        }
    }
}
