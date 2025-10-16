using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_n1_json_api
{
    public class Geo
    {
        public string lat { get; set; }
        public string lng { get; set; }

        public Geo() { }

        public Geo(string lat, string lng) 
        {
            this.lat = lat; 
            this.lng = lng;
        
        }
    }
}
