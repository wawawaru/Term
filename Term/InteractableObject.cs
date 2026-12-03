using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;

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
    }
}
