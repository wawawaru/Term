using System;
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
    public partial class MainWindow : Window
    {
        private GameLogic game_logic;
        private DispatcherTimer game_timer;
        private DateTime lastTickTime;

        private static readonly Brush ClassicFrameBrush = new SolidColorBrush(Color.FromRgb(239, 228, 184));
        private static readonly Brush HardFrameBrush = new SolidColorBrush(Color.FromRgb(225, 65, 65));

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

            ShowMainMenu();
        }

        private void ShowMainMenu()
        {
            game_timer.Stop();
            MenuOverlay.Visibility = Visibility.Visible;
            ModeSelectOverlay.Visibility = Visibility.Collapsed;
            GameFrameBorder.Visibility = Visibility.Collapsed;
            GameOverOverlay.Visibility = Visibility.Collapsed;
        }

        private void ShowModeSelect()
        {
            ClassicRecordText.Text = $"РЕКОРД: {game_logic.GetRecord(GameMode.Classic)}";
            HardRecordText.Text = $"РЕКОРД: {game_logic.GetRecord(GameMode.Hard)}";

            MenuOverlay.Visibility = Visibility.Collapsed;
            ModeSelectOverlay.Visibility = Visibility.Visible;
            GameFrameBorder.Visibility = Visibility.Collapsed;
            GameOverOverlay.Visibility = Visibility.Collapsed;
        }

        private void StartNewGame(GameMode mode)
        {
            GameFrameBorder.Background = (mode == GameMode.Classic)
                ? ClassicFrameBrush
                : HardFrameBrush;

            MenuOverlay.Visibility = Visibility.Collapsed;
            ModeSelectOverlay.Visibility = Visibility.Collapsed;
            GameOverOverlay.Visibility = Visibility.Collapsed;
            GameFrameBorder.Visibility = Visibility.Visible;

            game_logic.StartGame(mode);
            lastTickTime = DateTime.Now;
            game_timer.Start();
        }

        private void PlayMenu_Click(object sender, RoutedEventArgs e)
        {
            ShowModeSelect();
        }

        private void StartClassic_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame(GameMode.Classic);
        }

        private void StartHard_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame(GameMode.Hard);
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            ShowMainMenu();
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame(game_logic.CurrentMode);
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
            if (game_logic.Snake != null)
            {
                ScoreText.Text = $"СЧЁТ: {game_logic.Snake.Length}";
            }
            else
            {
                ScoreText.Text = "СЧЁТ: 1";
            }
        }

        private void OnGameOver(string message)
        {
            game_timer.Stop();
            GameOverReasonText.Text = message;
            GameOverOverlay.Visibility = Visibility.Visible;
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

            Brush gridLineBrush = new SolidColorBrush(Color.FromArgb(60, 0, 0, 0));

            for (int i = 0; i <= cells_per_row; i++)
            {
                double pos = i * one_cell_size;

                Line vLine = new Line
                {
                    X1 = pos,
                    Y1 = 0,
                    X2 = pos,
                    Y2 = field_size,
                    Stroke = gridLineBrush,
                    StrokeThickness = 0.5
                };
                GameCanvas.Children.Add(vLine);

                Line hLine = new Line
                {
                    X1 = 0,
                    Y1 = pos,
                    X2 = field_size,
                    Y2 = pos,
                    Stroke = gridLineBrush,
                    StrokeThickness = 0.5
                };
                GameCanvas.Children.Add(hLine);
            }
        }
    }
}