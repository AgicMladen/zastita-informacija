using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Zastita18553
{
    public class AppSettings
    {
        public string TargetFolder { get; set; }
        public string XFolder { get; set; }

    }


    public class Settings
    {

            private static readonly string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            private static AppSettings settings = new AppSettings();

            public static string TargetFolder
            {
                get => settings.TargetFolder;
                set
                {
                    settings.TargetFolder = value;
                    Save();
                }
            }

            public static string XFolder
            {
                get => settings.XFolder;
                set
                {
                    settings.XFolder = value;
                    Save();
                }
            }

            public static void Load()
            {
                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    settings = JsonSerializer.Deserialize<AppSettings>(json);
                }
            }
            public static void Save() 
            {
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true});
            
            
            }
    }
}
