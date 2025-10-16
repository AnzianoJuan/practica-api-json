using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_n1_json_api
{

    public class Sistema
    {
        public List<Cliente> Clientes { get; set; }

        public Sistema() { }

        public Sistema(List<Cliente> clientes)
        {
            this.Clientes = clientes;
        }

        public void MostrarListaClientes()
        {
            Console.WriteLine("LISTA DE CLIENTES : ");
            foreach (Cliente cliente in this.Clientes)
            {
                cliente.MostrarDatos();
                Console.WriteLine("-------------");
            }
        }

    }

   
}
