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
    public class FoodMeatball : Food
    {
        private static readonly Brush MeatballBrush = new ImageBrush(
            new BitmapImage(new Uri("C:\\Prog_Inter_Sem3\\Term\\Term\\Assets\\Meatball.png"))
        );
        public FoodMeatball(Point position) : base(position, MeatballBrush) { }
       
        protected override void ApplyEffect(Snake snake)
        {
            snake.LengthGrow(3);
            snake.ApplyTemporarySpeed(speedModifier: -3, durationSeconds: 3.0);
        }
    }
}
