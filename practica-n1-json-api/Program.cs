using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft;
using System.Net.Http;
using Newtonsoft.Json;

namespace practica_n1_json_api
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string uri;
            string cadena = "";
           
            //inicializacion de la lista generica con un valor por default por si no se puede deserializar el json.
            List<Cliente> clientes = new List<Cliente>();

            try
            {

                //conexion a la api atraves se client y la uri utilizado de la api.
                HttpClient client = new HttpClient();
                uri = "https://jsonplaceholder.typicode.com/users";
                
                // await nos va a a permitir que espere 
                cadena = await client.GetStringAsync(uri);
                
                
                //deserializacion de la lista de clientes , que luego se almacena en la clase "sistema".
                // se pisa el valor de la lista , nos permitira que no se lanze la excepcion

                clientes = JsonConvert.DeserializeObject<List<Cliente>>(cadena);

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            
            //creacion de clase generica en el cual , se va a instanciar y
            //pasar por parametro (en el constructor) la lista  de clientes deserializada del json.

            
            Sistema sistema = new Sistema(clientes);

            sistema.MostrarListaClientes();

        }
    }
}
