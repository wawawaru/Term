using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Term
{
    internal class GameLogic
    {
        public event Action FieldUpdated;
        public event Action StatsChanged;
        public event Action<string> GameOver;

        public SquareGrid Grid { get; private set; }
        public Snake Snake { get; private set; }
        public List<InteractableObject> Objects { get; private set; }
        public GameMode CurrentMode { get; private set; }
        public bool IsRunning { get; private set; }

        private ISaveService<Dictionary<GameMode, int>> recordSaver;
        private Dictionary<GameMode, int> records;
        private string path_to_records = "scores.json";
        private Random rng = new Random();

        private double time_till_next_move;

        public int CurrentRecord
        {
            get
            {
                return records[CurrentMode];
            }
        }

        public GameLogic()
        {
            Grid = new SquareGrid(gridCellNumberPerRow: 25, cellSize: 20);
            Objects = new List<InteractableObject>();

            recordSaver = new SaveRecord();
            records = recordSaver.Load(path_to_records);

            CurrentMode = GameMode.Classic;
            IsRunning = false;
        }

        public void StartGame(GameMode mode)
        {
            CurrentMode = mode;
            Objects.Clear();
            time_till_next_move = 0;

            Point start_position = new Point(Grid.GridCellNumberPerRow / 2, Grid.GridCellNumberPerRow / 2);
            Snake = new Snake(start_position);

            if (CurrentMode == GameMode.Hard)
            {
                SpawnRandomWalls(wallsCount: 6);
            }

            SpawnRandomFood();

            IsRunning = true;
            StatsChanged?.Invoke();
            FieldUpdated?.Invoke();
        }

        public void Update(double deltaSeconds)
        {
            if (!IsRunning) return;

            Snake.UpdateEffects(deltaSeconds);

            double stepInterval = Math.Max(0.06, 0.28 - (Snake.BaseSpeed * 0.03));
            time_till_next_move = time_till_next_move + deltaSeconds;

            if (time_till_next_move >= stepInterval)
            {
                time_till_next_move = 0;
                MakeStep();
            }

            StatsChanged?.Invoke();
        }
        private void MakeStep()
        {
            Snake.Move();

            if (!Grid.IsInside(Snake.Head))
            {
                TriggerGameOver("Смерть от стенки");
                return;
            }

            if (Snake.CheckSelfCollision())
            {
                TriggerGameOver("Смерть от себя-поедания");
                return;
            }

            InteractableObject collidedObj = Objects.FirstOrDefault(obj => obj.Occupies(Snake.Head));
            if (collidedObj != null)
            {
                collidedObj.OnCollision(Snake, this);
            }

            if (IsRunning)
            {
                FieldUpdated?.Invoke();
            }
        }
        public void OnFoodEaten(Food eatenFood)
        {
            Objects.Remove(eatenFood);
            SpawnRandomFood();
            StatsChanged?.Invoke();
        }
        public void TriggerGameOver(string reason)
        {
            if (!IsRunning) return;
            IsRunning = false;

            string recordNote = "";
            if (Snake.Length > records[CurrentMode])
            {
                records[CurrentMode] = Snake.Length;
                recordSaver.Save(records, path_to_records);
                recordNote = $"\nНовый рекорд для режима {CurrentMode}: {Snake.Length}!";
            }

            StatsChanged?.Invoke();
            FieldUpdated?.Invoke();
            GameOver?.Invoke(reason + recordNote);
        }
        public void ChangeSnakeDirection(Direction newDirection)
        {
            if (IsRunning && Snake != null)
            {
                Snake.ChangeDirection(newDirection);
            }
        }


        private void SpawnRandomFood()
        {
            int max_attempts_to_spawn = 250;

            for (int attempt = 0; attempt < max_attempts_to_spawn; attempt++)
            {
                int x = rng.Next(0, Grid.GridCellNumberPerRow);
                int y = rng.Next(0, Grid.GridCellNumberPerRow);
                Point position_of_food = new Point(x, y);

                Food candidateFood = CreateRandomFoodAt(position_of_food);

                if (CanPlaceObject(candidateFood))
                {
                    Objects.Add(candidateFood);
                    return;
                }
            }
        }
        private Food CreateRandomFoodAt(Point position)
        {
            int roll = rng.Next(0, 100);
            if (roll < 60)
                return new FoodApple(position);
            else if (roll < 80)
                return new FoodOrange(position);
            else
                return new FoodMeatball(position);
        }
    }
}
