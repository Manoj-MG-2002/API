using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Utilities
{
    public class AppSettingGetSet
    {
        public string GetObjectsApi { get; set; }
        public string PostObjectsApi { get; set; }
        public string PutObjectsApi { get; set; }
        public string DeleteObjectsApi { get; set; }
        public string APIChaining { get; set; }
        public string AuthGetApi { get; set; }
        public string ProjectApiKey { get; set; }
    }
    public class AppSettings
    {
        public static AppSettingGetSet config;

        static AppSettings()
        {
            string json = File.ReadAllText("Utilities/appSetting.json");
            config = JsonConvert.DeserializeObject<AppSettingGetSet>(json);

            
        }




    }
}
