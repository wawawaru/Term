using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Term
{
    public class GameLogic
    {
        public event Action FieldUpdated;
        public event Action StatsChanged;
        public event Action<string> GameOver;

        public SquareGrid Grid { get; private set; }
        public Snake Snake { get; private set; }
        public List<InteractableObject> Objects { get; private set; }
        public GameMode CurrentMode { get; private set; }
        public bool IsRunning { get; private set; }

        private InterfaceSaveRecord<Dictionary<GameMode, int>> recordSaver;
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
            Grid = new SquareGrid(gridCellNumberPerRow: 12, cellSize: 35);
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
                SpawnRandomWalls(number_of_walls: 3);
            }

            SpawnRandomFood();

            IsRunning = true;
            StatsChanged?.Invoke();
            FieldUpdated?.Invoke();
        }

        public void Update(double deltaSeconds)
        {
            if (!IsRunning) return;

            int old_speed = Snake.CurrentSpeed;
            Snake.UpdateEffects(deltaSeconds);

            if (Snake.CurrentSpeed != old_speed)
            {
                StatsChanged?.Invoke();
            }

            double stepInterval = Math.Max(0.04, 0.30 / (1 + (Snake.CurrentSpeed - 1) * 0.35));
            time_till_next_move += deltaSeconds;

            if (time_till_next_move >= stepInterval)
            {
                time_till_next_move = 0;
                MakeStep();
            }
        }
        private void MakeStep()
        {
            Point new_head = Snake.NewHeadPosition();

            if (!Grid.IsInside(new_head))
            {
                TriggerGameOver("Смерть от стенки");
                return;
            }

            InteractableObject collidedObj = Objects.FirstOrDefault(obj => obj.Occupies(new_head));
            if (collidedObj is Wall)
            {
                collidedObj.OnCollision(Snake, this);
                return;
            }

            Snake.Move();

            if (Snake.CheckSelfCollision())
            {
                TriggerGameOver("Смерть от себя-поедания");
                return;
            }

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

        private void SpawnRandomWalls(int number_of_walls)
        {
            int walls_already_spawned = 0;
            int max_attempts_to_spawn_walls = number_of_walls * 60;

            for (int attempt = 0; attempt < max_attempts_to_spawn_walls && walls_already_spawned < number_of_walls; attempt++)
            {
                int x = rng.Next(0, Grid.GridCellNumberPerRow);
                int y = rng.Next(0, Grid.GridCellNumberPerRow);
                Point start_position = new Point(x, y);

                Wall selected_wall = Wall_Randomizer(start_position);

                if (CanPlaceObject(selected_wall, avoidSnakeSpawnZone: true))
                {
                    Objects.Add(selected_wall);
                    walls_already_spawned = walls_already_spawned + 1;
                }
            }
        }
        private Wall Wall_Randomizer(Point start_position)
        {
            int type_of_wall = rng.Next(0, 3);
            switch (type_of_wall)
            {
                case 0:
                    int regular_wall_length = rng.Next(1, 4);
                    bool horizontal_or_not = rng.Next(0, 2) == 0;
                    return new RegularWall(start_position, regular_wall_length, horizontal_or_not);
                case 1:
                    return new LShapeWall(start_position);
                default:
                    return new CShapeWall(start_position);
            }
        }

        private bool CanPlaceObject(InteractableObject candidate, bool avoidSnakeSpawnZone = false)
        {
            foreach (Point cell in candidate.OccupiedCells)
            {
                if (!Grid.IsInside(cell))
                    return false;

                if (Snake.Segments.Contains(cell))
                    return false;

                if (Objects.Any(obj => obj.Occupies(cell)))
                    return false;

                if (candidate is Wall)
                {
                    for (int dx = -2; dx <= 2; dx++)
                    {
                        for (int dy = -2; dy <= 2; dy++)
                        {
                            Point neighbor = new Point(cell.X + dx, cell.Y + dy);
                            if (Objects.Any(obj => obj is Wall && obj.Occupies(neighbor)))
                            {
                                return false;
                            }
                        }
                    }
                }

                if (avoidSnakeSpawnZone)
                {
                    if (Math.Abs(cell.Y - Snake.Head.Y) <= 1 &&
                        cell.X >= Snake.Head.X && cell.X <= Snake.Head.X + 4)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        public int GetRecord(GameMode mode)
        {
            return records[mode];
        }
    }
}
