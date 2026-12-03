using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Term
{
    public class SquareGrid
    {
        public int GridCellNumberPerRow { get; }
        public double SingularCellPixelSize { get; }

        public double FieldWidth { get { return GridCellNumberPerRow * SingularCellPixelSize; } }
        public double FieldHeight { get { return GridCellNumberPerRow * SingularCellPixelSize; } }

        public SquareGrid(int gridCellNumberPerRow, double cellSize)
        {
            GridCellNumberPerRow = gridCellNumberPerRow;
            SingularCellPixelSize = cellSize;
        }

        public bool IsInside(Point cell)
        {
            return cell.X >= 0 && cell.X < GridCellNumberPerRow && cell.Y >= 0 && cell.Y < GridCellNumberPerRow;
        }

        public Point ToPixels(Point cell)
        {
            return new Point(cell.X * SingularCellPixelSize, cell.Y * SingularCellPixelSize);
        }
    }
}
