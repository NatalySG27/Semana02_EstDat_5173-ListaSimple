using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaSimple ls = new ListaSimple();
            Console.WriteLine("Datos:");
            ls.Insertar("Anthony");
            ls.Insertar("Juan");
            ls.Insertar("Maria");
            ls.Insertar("Carlos");

            ls.Mostrar();

            //ls.Buscar(Dato);

            Console.WriteLine("*******************");
            ls.Eliminar("Maria");
            ls.Mostrar();
        }
    }
}
