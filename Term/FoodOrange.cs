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
    internal class FoodOrange : Food
    {
        public FoodOrange(Point position, Brush fillBrush): base(position, fillBrush) 
        {
            fillBrush = Brushes.Orange;
        }
        protected override void ApplyEffect(Snake snake)
        {
            snake.ApplyTemporarySpeed(speedModifier: 3, durationSeconds: 3.0);
        }
    }
}
