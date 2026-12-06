using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Term
{
    public abstract class Wall : InteractableObject
    {
        private static readonly Brush WallBrush = new ImageBrush(
            new BitmapImage(new Uri("C:\\Prog_Inter_Sem3\\Term\\Term\\Assets\\Wall.png"))
        );
        protected Wall() : base(WallBrush)
        {
        }

        public override void OnCollision(Snake snake, GameLogic logic)
        {
            logic.TriggerGameOver("Смерть от препятствия");
        }
    }
}
