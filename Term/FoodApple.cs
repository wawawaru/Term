using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Term
{
    public class FoodApple : Food
    {
        private static readonly Brush AppleBrush = new ImageBrush(
            new BitmapImage(new Uri("C:\\Prog_Inter_Sem3\\Term\\Term\\Assets\\Apple.png"))
        );
        public FoodApple(Point position) : base(position, AppleBrush) {}
        protected override void ApplyEffect(Snake snake)
        {
            snake.LengthGrow(1);
            snake.IncreaseBaseSpeed(1);
        }
    }
}
