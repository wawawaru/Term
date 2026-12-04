using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;

namespace Term
{
    public class SaveRecord : InterfaceSaveRecord<Dictionary<GameMode, int>>
    {
        private JsonSerializerOptions options;
        public SaveRecord() 
        {
            options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }
    }
}
