using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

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
    }
}
