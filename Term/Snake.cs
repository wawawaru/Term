using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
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
        private Brush fillBrush = Brushes.Green;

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
        private Point NewHeadPosition()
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
            if (segmentsCount > 0)
                pendingGrowth = pendingGrowth + segmentsCount;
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
            foreach (Point segment in Segments)
            {
                Rectangle rect = new Rectangle
                {
                    Width = grid.SingularCellPixelSize,
                    Height = grid.SingularCellPixelSize,
                    Fill = fillBrush,
                    Stroke = Brushes.DarkGreen,
                    StrokeThickness = 1
                };
                Point pixelPos = grid.ToPixels(segment);
                rect.RenderTransform = new TranslateTransform(pixelPos.X, pixelPos.Y);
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
