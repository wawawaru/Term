using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Term
{
    public class CShapeWall : Wall
    {
        public CShapeWall(Point start)
        {
            OccupiedCells.Add(new Point(start.X + 1, start.Y));
            OccupiedCells.Add(new Point(start.X, start.Y));

            OccupiedCells.Add(new Point(start.X, start.Y + 1));
            OccupiedCells.Add(new Point(start.X, start.Y + 2));

            OccupiedCells.Add(new Point(start.X, start.Y + 3));
            OccupiedCells.Add(new Point(start.X + 1, start.Y + 3));
        }
    }
}
