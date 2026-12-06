using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Term
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GameLogic game_logic;
        private DispatcherTimer game_timer;
        private DateTime lastTickTime;

        public MainWindow()
        {
            InitializeComponent();

            game_logic = new GameLogic();

            GameCanvas.Width = game_logic.Grid.FieldWidth;
            GameCanvas.Height = game_logic.Grid.FieldHeight;

            game_logic.FieldUpdated += OnFieldUpdated;
            game_logic.StatsChanged += OnStatsChanged;
            game_logic.GameOver += OnGameOver;

            game_timer = new DispatcherTimer();
            game_timer.Interval = TimeSpan.FromMilliseconds(25);
            game_timer.Tick += GameTimer_Tick;

            DrawGridLines();
            OnStatsChanged();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            double deltaSeconds = (now - lastTickTime).TotalSeconds;
            lastTickTime = now;

            game_logic.Update(deltaSeconds);
        }

        private void OnFieldUpdated()
        {
            GameCanvas.Children.Clear();
            DrawGridLines();

            foreach (InteractableObject obj in game_logic.Objects)
            {
                foreach (Rectangle sprite in obj.GetSprites(game_logic.Grid))
                {
                    GameCanvas.Children.Add(sprite);
                }
            }

            if (game_logic.Snake != null)
            {
                foreach (Rectangle one_segment_sprite in game_logic.Snake.GetSprites(game_logic.Grid))
                {
                    GameCanvas.Children.Add(one_segment_sprite);
                }
            }
        }

        private void OnStatsChanged()
        {
            if (game_logic.CurrentMode == GameMode.Classic)
            {
                ModeText.Text = "Классический";
            }
            else
            {
                ModeText.Text = "Сложный (со стенами)";
            }

            RecordText.Text = game_logic.CurrentRecord.ToString();

            if (game_logic.Snake != null)
            {
                ScoreText.Text = game_logic.Snake.Length.ToString();
                SpeedText.Text = game_logic.Snake.CurrentSpeed.ToString();
            }
            else
            {
                ScoreText.Text = "1";
                SpeedText.Text = "1";
            }
        }

        private void OnGameOver(string message)
        {
            game_timer.Stop();
            MessageBox.Show(message, "Конец игры", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void StartClassic_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame(GameMode.Classic);
        }

        private void StartHard_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame(GameMode.Hard);
        }

        private void StartNewGame(GameMode mode)
        {
            game_logic.StartGame(mode);
            lastTickTime = DateTime.Now;
            game_timer.Start();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Up:
                case Key.W:
                    game_logic.ChangeSnakeDirection(Direction.Up);
                    e.Handled = true;
                    break;
                case Key.Down:
                case Key.S:
                    game_logic.ChangeSnakeDirection(Direction.Down);
                    e.Handled = true;
                    break;
                case Key.Left:
                case Key.A:
                    game_logic.ChangeSnakeDirection(Direction.Left);
                    e.Handled = true;
                    break;
                case Key.Right:
                case Key.D:
                    game_logic.ChangeSnakeDirection(Direction.Right);
                    e.Handled = true;
                    break;
            }
        }

        private void DrawGridLines()
        {
            int cells_per_row = game_logic.Grid.GridCellNumberPerRow;
            double one_cell_size = game_logic.Grid.SingularCellPixelSize;
            double field_size = game_logic.Grid.FieldWidth;

            for (int i = 0; i <= cells_per_row; i++)
            {
                double pos = i * one_cell_size;

                Line vLine = new Line
                {
                    X1 = pos,
                    Y1 = 0,
                    X2 = pos,
                    Y2 = field_size,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                GameCanvas.Children.Add(vLine);

                Line hLine = new Line
                {
                    X1 = 0,
                    Y1 = pos,
                    X2 = field_size,
                    Y2 = pos,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                GameCanvas.Children.Add(hLine);
            }
        }
    }
}