namespace SnakeGame
{
    public class Snake
    {
        #region Поля и свойства
        internal List<Point> body; // Позиции сегментов тела змеи
        private List<int> bodyDirections; // Направления для сегментов
        private int direction; // Текущее направление змеи
        
        public Snake()
        {
            body = new List<Point> { new Point(400, 300), new Point(400, 350) }; // Начальная голова и хвост
            bodyDirections = new List<int> { 1, 1 }; // Начальное направление
            direction = 1; // Начальное направление (вверх)
        }
        
        #endregion
        
        #region Методы
        
        /// <summary>
        /// Выбор направления движения змеи по клавише.
        /// </summary>
        /// <param name="key">Нажатая клавиша.</param>
        public void ChangeDirection(Keys key)
        {
            switch (key)
            {
                case Keys.Up: if (direction != 3) direction = 1; break; // Вверх
                case Keys.W: if (direction != 3) direction = 1; break;
                case Keys.Down: if (direction != 1) direction = 3; break; // Вниз
                case Keys.S: if (direction != 1) direction = 3; break;
                case Keys.Left: if (direction != 2) direction = 4; break; // Влево
                case Keys.A: if (direction != 2) direction = 4; break;
                case Keys.Right: if (direction != 4) direction = 2; break; // Вправо
                case Keys.D: if (direction != 4) direction = 2; break;
            }
        }
        
        /// <summary>
        /// Движение змеи.
        /// </summary>
        public void Move()
        {
            Point head = body.First();
            Point newHead = head;

            bodyDirections.Insert(0, direction); // Запоминаем текущее направление

            switch (direction)
            {
                case 1: newHead.Y -= 50; break; // Вверх
                case 2: newHead.X += 50; break; // Вправо
                case 3: newHead.Y += 50; break; // Вниз
                case 4: newHead.X -= 50; break; // Влево
            }

            // Обработка границ
            if (newHead.X < 0) newHead.X = 750; 
            else if (newHead.X > 750) newHead.X = 0; 
            if (newHead.Y < 0) newHead.Y = 550; 
            else if (newHead.Y > 550) newHead.Y = 0; 

            body.Insert(0, newHead);
            // Удаляем нижний сегмент, если змея не выросла
            if (body.Count > 2) body.RemoveAt(body.Count - 1); 
        }
        
        /// <summary>
        /// Проверка на столкновение головы змеи с телом.
        /// </summary>
        /// <returns></returns>
        public bool HasCollided() => body.Skip(1).Contains(body.First());
        
        /// <summary>
        /// Проверка на прохождение головы змеи участка с едой.
        /// </summary>
        /// <param name="food">Управление параметрами еды.</param>
        /// <returns></returns>
        public bool IsEating(Food food)
        {
            if (body.First() == food.Position)
            {
                body.Add(body.Last());
                bodyDirections.Add(bodyDirections.Last()); // Запоминаем направление последнего сегмента
                return true;
            }
            return false;
        }
        
        /// <summary>
        /// Возврат змеи в начальное положение.
        /// </summary>
        public void Reset()
        {
            body.Clear();
            bodyDirections.Clear();
            body.Add(new Point(400, 300));
            body.Add(new Point(400, 350)); // Хвост
            bodyDirections.Add(1);
            bodyDirections.Add(1); // Начальное направление
            direction = 1;
        }
        
        /// <summary>
        /// Отрисовка головы, хвоста, тела змеи в зависимости от направления.
        /// </summary>
        /// <param name="g"></param>
        /// <param name="imageManager">объект, для отрисовки изображения.</param>
        public void Draw(Graphics g, ImageManager imageManager)
        {
            for (int i = 0; i < body.Count; i++)
            {
                Image image;
                if (i == 0)
                {
                    // Голова змеи
                    image = imageManager.GetSnakeHead(direction);
                }
                else if (i == body.Count - 1)
                {
                    // Хвост
                    image = imageManager.GetSnakeTail(bodyDirections[i - 1]);
                }
                else
                {
                    // Определяем, надо ли отображать изгиб
                    int previousDirection = bodyDirections[i - 1];
                    int currentDirection = bodyDirections[i];
                    
                    if (IsTurn(previousDirection, currentDirection))
                    {
                        // Изгиб
                        image = imageManager.GetSnakeCurve(previousDirection, currentDirection);
                    }
                    else
                    {
                        // Тело
                        image = imageManager.GetSnakeBody(currentDirection);
                    }
                }
                g.DrawImage(image, body[i].X, body[i].Y, 50, 50);
            }
        }
        
        /// <summary>
        /// Проверка, произошел ли поворот змейки.
        /// </summary>
        /// <param name="previousDirection">Предыдущее направление.</param>
        /// <param name="currentDirection">Текущее направление.</param>
        /// <returns></returns>
        private bool IsTurn(int previousDirection, int currentDirection)
        {
            return (previousDirection == 1 && currentDirection == 2) || 
                   (previousDirection == 2 && currentDirection == 1) || 
                   (previousDirection == 1 && currentDirection == 4) || 
                   (previousDirection == 4 && currentDirection == 1) || 
                   (previousDirection == 3 && currentDirection == 2) || 
                   (previousDirection == 2 && currentDirection == 3) || 
                   (previousDirection == 3 && currentDirection == 4) || 
                   (previousDirection == 4 && currentDirection == 3);
        }
        
        #endregion
    }
}