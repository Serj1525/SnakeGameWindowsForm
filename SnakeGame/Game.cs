using Timer = System.Windows.Forms.Timer;

namespace SnakeGame
{
    public class Game
    {
        #region Поля и свойства

        private Snake snake;
        private Food food;
        private SoundManager soundManager;
        private ImageManager imageManager;
        private Timer gameTimer;
        private int initialSpeed = 200; // Начальная скорость игры.
        public int Speed { get; private set; }
        public int Score { get; private set; }
        public bool IsPaused { get; private set; }
        public Form GameForm { get; set; }

        public Game()
        {
            GameForm = new SnakeGame(this);
            InitializeGame();
        }

        #endregion

        #region Методы

        /// <summary>
        /// Задание начальных параметров игры.
        /// </summary>
        private void InitializeGame()
        {
            snake = new Snake();
            food = new Food();
            soundManager = new SoundManager();
            imageManager = new ImageManager();
            Speed = initialSpeed;
            IsPaused = false;

            gameTimer = new Timer();
            gameTimer.Interval = initialSpeed;
            ShowWelcomeMessage();
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
            GameForm.KeyDown += OnKeyDown;
            soundManager.PlayRandomBackgroundMusic();
        }

        /// <summary>
        /// Управление паузой, выходом, перезапуском игры по клавише. 
        /// </summary>
        /// <param name="sender">Вывод действия при нажатой клавише.</param>
        /// <param name="e">Обработка нажатия клавиши.</param>
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.P:
                    TogglePause();
                    break;
                case Keys.Escape:
                    EndGame();
                    break;
                case Keys.R:
                    RestartGame();
                    break;
                default:
                    snake.ChangeDirection(e.KeyCode);
                    break;
            }
        }

        /// <summary>
        /// Действия при паузе.
        /// </summary>
        private void TogglePause()
        {
            if (IsPaused)
            {
                gameTimer.Start();
            }
            else
            {
                gameTimer.Stop();
            }

            IsPaused = !IsPaused;
        }

        /// <summary>
        /// Действия при перезагрузке игры.
        /// </summary>
        public void RestartGame()
        {
            Score = 0;
            Speed = initialSpeed;
            gameTimer.Interval = initialSpeed;
            snake.Reset();
            food.Generate(snake);
            IsPaused = false;
            gameTimer.Start();
            soundManager.PlayRandomStartSound();
        }

        /// <summary>
        /// Действия в случае столкновения и поедания пищи.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GameLoop(object sender, EventArgs e)
        {
            snake.Move();
            if (snake.HasCollided())
            {
                EndGame();
                return;
            }

            if (snake.IsEating(food))
            {
                HandleFoodConsumption();
            }

            GameForm.Invalidate();
        }

        /// <summary>
        /// Действия при поедании еды.
        /// </summary>
        private void HandleFoodConsumption()
        {
            soundManager.PlayRandomEatSound();
            imageManager.SetRandomFoodImage();
            food.Generate(snake);
            IncreaseSpeed();
            Score++;
        }

        /// <summary>
        /// Набор скорости.
        /// </summary>
        private void IncreaseSpeed()
        {
            Speed = Math.Max(30, Speed - 5);
            gameTimer.Interval = Speed;
        }

        /// <summary>
        /// Действия в случае конца игры.
        /// </summary>
        public void EndGame()
        {
            try
            {
                if (Score < 15)
                {
                    soundManager.PlayRandomLaughSound();
                }
                else if (Score >= 15 && Score < 25)
                {
                    soundManager.PlayRandomBadSound();
                }
                else
                {
                    soundManager.PlayRandomGoodSound();
                }

                gameTimer.Stop();
                gameTimer.Interval = initialSpeed;
                string message = "GAME OVER! Твой счёт: " + (Score * 10) + "\n";
                DialogResult result = MessageBox.Show(message + "Может ещё по одной?", "Игра окончена",
                    MessageBoxButtons.OKCancel);
                if (result == DialogResult.OK)
                {
                    RestartGame();
                }
                else
                {
                    soundManager.PlayRandomByeSound();
                    Thread.Sleep(soundManager.CurrentTrackLength);
                    GameForm.Close();
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// Отрисовка счета, змеи и еды в форме.
        /// </summary>
        /// <param name="g">Вывод графики.</param>
        public void Draw(Graphics g)
        {
            snake.Draw(g, imageManager);
            food.Draw(g, imageManager);
            DrawScoreAndSpeed(g);
        }

        /// <summary>
        /// Отрисовка счета и скорости в форме. Вывод сообщения на паузе.
        /// </summary>
        /// <param name="g"></param>
        private void DrawScoreAndSpeed(Graphics g)
        {
            g.DrawString($"Счёт: {Score * 10} очков", new Font("TimesNewRoman", 16, FontStyle.Bold), Brushes.Red,
                new PointF(10, 10));
            g.DrawString($"Скорость: {1000 / Speed} км/ч", new Font("Arial", 16, FontStyle.Bold), Brushes.Red,
                new PointF(250, 10));
            if (IsPaused)
            {
                g.DrawString("Игра на паузе", new Font("Arial", 24, FontStyle.Bold), Brushes.Red, new PointF(250, 200));
            }
        }

        /// <summary>
        /// Вывод приветственного сообщения в начале игры.
        /// </summary>
        public void ShowWelcomeMessage()
        {
            soundManager.PlayRandomHelloSound();
            Thread.Sleep(100);
            soundManager.PlayRandomOpeningMusic();
            DialogResult result = MessageBox.Show("Привет малыш!" +
                                                  "\nПравила просты: набирай очки и получишь ..." +
                                                  "\nничего..." +
                                                  "\nНу что, начнем?", "SnakeGame WindowsForms",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes)
            {
                soundManager.PlayRandomStartSound();
            }
            else if (result == DialogResult.No)
            {
                soundManager.PlayRandomByeSound();
                Thread.Sleep(soundManager.CurrentTrackLength);
                GameForm.Close();
            }
        }
        
        #endregion
    }
}