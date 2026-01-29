using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace API.Responses
{
    public class AuthDemo
    {
        public string page { get; set; }
        public string per_page { get; set; }
        public int total { get; set; }
        public int total_pages { get; set; }

        [JsonProperty("data")]
        public List<AuthData> Data { get; set; }

    }
    public class AuthData
    {
        public int id {  get; set; }
        public string email { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string avatar { get; set; }

        public  AuthData() { }

        public  AuthData(int id, string email, string first_name, string last_name, string avatar)
        {
            this.id = id;
            this.email = email;
            this.first_name = first_name;
            this.last_name = last_name;
            this.avatar = avatar;
        }
    }

   
}
