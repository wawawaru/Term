using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Term
{
    public abstract class Wall : InteractableObject
    {
        protected Wall() : base(Brushes.Black)
        {
        }

        public override void OnCollision(Snake snake, GameLogic logic)
        {
            logic.TriggerGameOver("Смерть от препятствия");
        }
    }
}
