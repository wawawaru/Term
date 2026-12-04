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
    public class RegularWall : Wall
    {
        public RegularWall(Point start, int length, bool isHorizontal)
        {
            double x, y;

            for (int i = 0; i < length; i++)
            {
                if (isHorizontal)
                {
                    x = start.X + i;
                    y = start.Y;
                }
                else
                {
                    x = start.X;
                    y = start.Y + i;
                }
                OccupiedCells.Add(new Point(x, y));
            }
        }
    }
}
