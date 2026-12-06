using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;

namespace Term
{
    public abstract class Food : InteractableObject
    {
        public Food(Point position, Brush fillBrush) : base(fillBrush)
        {
            OccupiedCells.Add(position);
        }
        protected abstract void ApplyEffect(Snake snake);

        public override void OnCollision(Snake snake, GameLogic logic)
        {
            ApplyEffect(snake);
            logic.OnFoodEaten(this);
        }
    }
}
