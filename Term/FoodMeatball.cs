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
    public class FoodMeatball : Food
    {
        public FoodMeatball(Point position, Brush fillBrush) : base(position, fillBrush)
        {
            fillBrush = Brushes.Brown;
        }
        protected override void ApplyEffect(Snake snake)
        {
            snake.LengthGrow(3);
            snake.ApplyTemporarySpeed(speedModifier: -3, durationSeconds: 3.0);
        }
    }
}
