using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_n1_json_api
{
    public abstract class Persona
    {
        public string name { get; set; }
        public string email { get; set; }

        public Persona() { }

        public Persona(string name, string email)
        {
            this.name = name;
            this.email = email;
        }

        public abstract void MostrarDatos();


    }
}
