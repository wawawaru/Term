using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Term
{
    public class Snake
    {
        public List<Point> Segments { get; private set; }
        public Direction CurrentDirection { get; private set; }
        public int BaseSpeed { get; private set; }
        public int Length
        {
            get { return Segments.Count; }
        }
        public Point Head
        {
            get { return Segments[0]; }
        }

        private int pendingGrowth;
        private int tempSpeedModifier;
        private double effectTimeRemaining;

        private static readonly Brush HeadBrush = LoadBrush("C:\\Prog_Inter_Sem3\\Term\\Term\\Assets\\SnakeHead.png", Brushes.DarkGreen);
        private static readonly Brush BodyBrush = LoadBrush("C:\\Prog_Inter_Sem3\\Term\\Term\\Assets\\SnakeSegment.png", Brushes.Green);
        private static Brush LoadBrush(string uriPath, Brush fallbackBrush)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage(new Uri(uriPath));
                return new ImageBrush(bitmap);
            }
            catch
            {
                return fallbackBrush;
            }
        }
        public Snake(Point startPosition)
        {
            Segments = new List<Point> { startPosition };
            CurrentDirection = Direction.Right;
            BaseSpeed = 1;
            pendingGrowth = 0;
            tempSpeedModifier = 0;
            effectTimeRemaining = 0;
        }

        public void ChangeDirection(Direction newDirection)
        {
            if (Length > 1)
            {
                if (CurrentDirection == Direction.Up && newDirection == Direction.Down) 
                    { return; }
                if (CurrentDirection == Direction.Down && newDirection == Direction.Up)
                    { return; }
                if (CurrentDirection == Direction.Left && newDirection == Direction.Right)
                    { return; }
                if (CurrentDirection == Direction.Right && newDirection == Direction.Left)
                    { return; }
            }

            CurrentDirection = newDirection;
        }
        public void Move()
        {
            Point newHead = NewHeadPosition();
            Segments.Insert(0, newHead);

            if (pendingGrowth > 0)
            {
                pendingGrowth = pendingGrowth - 1;
            }
            else
            {
                Segments.RemoveAt(Segments.Count - 1);
            }
        }
        public Point NewHeadPosition()
        {
            Point head = Head;
            switch (CurrentDirection)
            {
                case Direction.Up:
                    return new Point(head.X, head.Y - 1);
                case Direction.Down:
                    return new Point(head.X, head.Y + 1);
                case Direction.Left:
                    return new Point(head.X - 1, head.Y);
                case Direction.Right:
                    return new Point(head.X + 1, head.Y);
                default:
                    return head;
            }
        }

        public void LengthGrow(int segmentsCount)
        {
            if (segmentsCount <= 0) return;

            Point tail = Segments[Segments.Count - 1];
            for (int i = 0; i < segmentsCount; i++)
            {
                Segments.Add(tail);
            }
        }
        public void IncreaseBaseSpeed(int amount)
        {
            BaseSpeed = BaseSpeed + amount;
        }
        public void ApplyTemporarySpeed(int speedModifier, double durationSeconds)
        {
            tempSpeedModifier = speedModifier;
            effectTimeRemaining = durationSeconds;
        }
        public void UpdateEffects(double deltaSeconds)
        {
            if (effectTimeRemaining > 0)
            {
                effectTimeRemaining = effectTimeRemaining - deltaSeconds;
                if (effectTimeRemaining <= 0)
                {
                    effectTimeRemaining = 0;
                    tempSpeedModifier = 0;
                }
            }
        }

        public bool CheckSelfCollision()
        {
            for (int i = 1; i < Segments.Count; i++)
            {
                if (Segments[i] == Head)
                    return true;
            }
            return false;
        }

        public List<Rectangle> GetSprites(SquareGrid grid)
        {
            List<Rectangle> sprites = new List<Rectangle>();
            double cellSize = grid.SingularCellPixelSize;

            for (int i = 0; i < Segments.Count; i++)
            {
                bool isHead = (i == 0);

                Rectangle rect = new Rectangle
                {
                    Width = cellSize,
                    Height = cellSize,
                    Fill = isHead ? HeadBrush : BodyBrush
                };

                TransformGroup transforms = new TransformGroup();

                if (isHead)
                {
                    double angle = 0;
                    switch (CurrentDirection)
                    {
                        case Direction.Down:
                            angle = 90;
                            break;
                        case Direction.Left:
                            angle = 180;
                            break;
                        case Direction.Up:
                            angle = 270;
                            break;
                    }
                    transforms.Children.Add(new RotateTransform(angle, cellSize / 2, cellSize / 2));
                }

                Point pixelPos = grid.ToPixels(Segments[i]);
                transforms.Children.Add(new TranslateTransform(pixelPos.X, pixelPos.Y));
                rect.RenderTransform = transforms;

                sprites.Add(rect);
            }

            return sprites;
        }

        public int CurrentSpeed
        {
            get { return Math.Max(1, BaseSpeed + tempSpeedModifier); }
        }
    }

}
