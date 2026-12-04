using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Term
{
    internal class GameLogic
    {
        public SquareGrid Grid { get; private set; }
        public Snake Snake { get; private set; }
        public List<InteractableObject> Objects { get; private set; }
        public GameMode CurrentMode { get; private set; }
        public bool IsRunning { get; private set; }

        private ISaveService<Dictionary<GameMode, int>> recordSaver;
        private Dictionary<GameMode, int> records;
        private string path_to_records = "scores.json";
        private Random _rng = new Random();

        private double time_till_next_move;

        public int CurrentRecord
        {
            get
            {
                return records[CurrentMode];
            }
        }
    }
}
