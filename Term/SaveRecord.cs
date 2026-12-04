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
        public Dictionary<GameMode, int> Load(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                var records = JsonSerializer.Deserialize<Dictionary<GameMode, int>>(json, options);
                if (records != null)
                {
                    if (!records.ContainsKey(GameMode.Classic))
                    {
                        records[GameMode.Classic] = 0;
                    }
                    if (!records.ContainsKey(GameMode.Hard))
                    {
                        records[GameMode.Hard] = 0;
                    }
                    return records;
                }
            }

            return new Dictionary<GameMode, int>
            {
                { GameMode.Classic, 0 },
                { GameMode.Hard, 0 }
            };
        }
        public void Save(Dictionary<GameMode, int> data, string path)
        {
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }
    }
}
