using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace API.Responses
{
  
        public class ObjectResponse
       {

        public string id { get; set; }
        public  string name { get; set; }

        [JsonProperty("data")]
        public ObjectData Data { get; set; }
    }

        public class ObjectData
        {
        [JsonProperty("year")]
        public int year { get; set; }
            

        [JsonProperty("price")]
        public double price { get; set; }
            
        [JsonProperty("CPU model")]
        public string cpuModel { get; set; }

        [JsonProperty("Hard disk size")]
        public string hardDiskSize { get; set; }


        public ObjectData() { }

        public ObjectData(int year, double price, string cpuModel, string hardDiskSize)
        {
            this.year = year;
            this.price = price;
            this.cpuModel = cpuModel;
            this.hardDiskSize = hardDiskSize;
        }

    }
}
