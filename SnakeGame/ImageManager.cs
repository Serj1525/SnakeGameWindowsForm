namespace SnakeGame
{
    public class ImageManager
    {
        #region Поля и свойства
        
        private Image[] snakeHeadImages;
        private Image[] snakeBodyImages;
        private Image[] snakeTailImages; 
        private Image[,] snakeCurveImages;
        private Image foodImage;

        public ImageManager()
        {
            LoadImages();
        }
        
        #endregion
        
        #region Методы
        /// <summary>
        /// Загрузка изображений из папки Picture.
        /// </summary>
        private void LoadImages()
        {
            snakeHeadImages = new Image[4]
            {
                Image.FromFile("Picture/Snake/snakeHeadUp.png"),
                Image.FromFile("Picture/Snake/snakeHeadRight.png"),
                Image.FromFile("Picture/Snake/snakeHeadDown.png"),
                Image.FromFile("Picture/Snake/snakeHeadLeft.png")
            };
            
            // Загрузка изображений тела змеи.
            snakeBodyImages = new Image[4]
            {
                Image.FromFile("Picture/Snake/snakeBodyUp.png"),
                Image.FromFile("Picture/Snake/snakeBodyRight.png"),
                Image.FromFile("Picture/Snake/snakeBodyDown.png"),
                Image.FromFile("Picture/Snake/snakeBodyLeft.png")
            };
            
            // Загрузка изображений хвоста змеи.
            snakeTailImages = new Image[4]
            {
                Image.FromFile("Picture/Snake/snakeTailUp.png"),
                Image.FromFile("Picture/Snake/snakeTailRight.png"),
                Image.FromFile("Picture/Snake/snakeTailDown.png"),
                Image.FromFile("Picture/Snake/snakeTailLeft.png")
                
            };

            // Массив для изображений изгибов.
            snakeCurveImages = new Image[4, 4];
            // 0 - вверх, 1 - вправо, 2 - вниз, 3 - влево.
            snakeCurveImages[0, 1] = Image.FromFile("Picture/Snake/snakeCurveUpRight.png"); // Вверх-Вправо
            snakeCurveImages[0, 3] = Image.FromFile("Picture/Snake/snakeCurveUpLeft.png"); // Вверх-Влево
            snakeCurveImages[1, 0] = Image.FromFile("Picture/Snake/snakeCurveRightUp.png"); // Вправо-Вверх
            snakeCurveImages[1, 2] = Image.FromFile("Picture/Snake/snakeCurveRightDown.png"); // Вправо-Вниз
            snakeCurveImages[2, 1] = Image.FromFile("Picture/Snake/snakeCurveDownRight.png"); // Вниз-Вправо
            snakeCurveImages[2, 3] = Image.FromFile("Picture/Snake/snakeCurveDownLeft.png"); // Вниз-Влево
            snakeCurveImages[3, 0] = Image.FromFile("Picture/Snake/snakeCurveLeftUp.png"); // Влево-Вверх
            snakeCurveImages[3, 2] = Image.FromFile("Picture/Snake/snakeCurveLeftDown.png"); // Влево-Вниз
            
            SetRandomFoodImage();
        }
        
        /// <summary>
        /// Установка случайного изображения еды.
        /// </summary>
        /// <exception cref="Exception">Проверка исключений.</exception>
        public void SetRandomFoodImage()
        {
            string[] foodFiles = Directory.GetFiles("Picture/Food", "*.png");
            if (foodFiles.Length > 0)
            {
                int index = new Random().Next(foodFiles.Length);
                foodImage = Image.FromFile(foodFiles[index]);
            }
            else
            {
                throw new Exception("Нет доступных изображений еды в папке Picture/Food");
            }
        }

        #endregion
        
        #region Конструкторы
        /// <summary>
        /// Вывод изображения головы змеи в зависимости от направления.
        /// </summary>
        /// <param name="direction">Направление элемента змеи</param>
        /// <returns>Возврат изображения элемента в нужном направлении</returns>
        public Image GetSnakeHead(int direction)
        {
            return snakeHeadImages[direction - 1];
        }
        
        /// <summary>
        /// Вывод изображения тела змеи в зависимости от направления.
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public Image GetSnakeBody(int direction)
        {
            return snakeBodyImages[direction - 1];
        }
        
        /// <summary>
        /// Выбор изображения хвоста змеи в зависимости от направления.
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public Image GetSnakeTail(int direction)
        {
            return snakeTailImages[direction - 1];
        }
        
        /// <summary>
        /// Выбор изображения изгиба змеи в зависимости от текущего и
        /// предыдущего направления элемента.
        /// </summary>
        /// <param name="previousDirection">Направление предыдущего сегмента.</param>
        /// <param name="currentDirection">Направление текущего сегмента.</param>
        /// <returns></returns>
        public Image GetSnakeCurve(int previousDirection, int currentDirection)
        {
            return snakeCurveImages[previousDirection - 1, currentDirection - 1];
        }
        
        /// <summary>
        /// Получение изображения еды.
        /// </summary>
        /// <returns></returns>
        public Image GetFood()
        {
            return foodImage;
        }
        
        #endregion
    }
}