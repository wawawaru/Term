using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using System.Windows.Shapes;

namespace Term
{
    public abstract class InteractableObject
    {
        public List<Point> OccupiedCells { get; protected set; }

        protected Brush fillBrush;

        protected InteractableObject(Brush fillBrush)
        {
            this.fillBrush = fillBrush;
            OccupiedCells = new List<Point>();
        }

        public bool Occupies(Point cell)
        {
            return OccupiedCells.Contains(cell);
        }

        public List<Rectangle> GetSprites(SquareGrid grid)
        {
            List<Rectangle> sprites = new List<Rectangle>();
            foreach (Point cell in OccupiedCells)
            {
                Rectangle rect = new Rectangle
                {
                    Width = grid.SingularCellPixelSize,
                    Height = grid.SingularCellPixelSize,
                    Fill = fillBrush,
                    //Stroke = Brushes.Black,
                    //StrokeThickness = 1
                };

                Point pixelPos = grid.ToPixels(cell);
                rect.RenderTransform = new TranslateTransform(pixelPos.X, pixelPos.Y);
                sprites.Add(rect);
            }
            return sprites;
        }

        public abstract void OnCollision(Snake snake, GameLogic logic);
    }
}
