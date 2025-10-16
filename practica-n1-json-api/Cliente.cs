using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_n1_json_api
{
    public class Cliente : Persona
    {
        public int id { get; set; }
        public string username { get; set; }
        public Address address { get; set; }
        public string phone { get; set; }
        public string website { get; set; }
        public Company company { get; set; }

        public Cliente() { }

        public Cliente(int id, string name, string username, string email, Address address, string phone, string website, Company company) : base(name,email) 
        {
            this.id = id;
            this.name = name;
            this.username = username;
            this.email = email;
            this.address = address;
            this.phone = phone;
            this.website = website;
            this.company = company;
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"NOMBRE : {this.name}");
            Console.WriteLine($"EMAIL : {this.email}");
            Console.WriteLine($"TELEFONO : {this.phone}");
            Console.WriteLine($"CIUDAD : {this.address.city}");
            Console.WriteLine($"EMPRESA : {this.company.name}");

        }


    }
}
