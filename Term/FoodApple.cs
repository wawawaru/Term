using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using System.Windows.Media.Animation;

namespace Term
{
    public class FoodApple : Food
    {
        public FoodApple(Point position, Brush fillBrush) : base(position, fillBrush) 
        {
            fillBrush = Brushes.Red;
        }
        protected override void ApplyEffect(Snake snake)
        {
            snake.LengthGrow(1);
            snake.SpeedIncrease(1);
        }
    }
}
