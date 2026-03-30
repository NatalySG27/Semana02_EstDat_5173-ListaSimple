using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaSimple
    {
        //Datos que vamos a guardar
        public Nodo primero = null;

        public void Insertar(String d)
        {
            //1. Crear un nuevo Nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                //Ubicar al último
                Nodo temp = primero; //temp -> temporal

                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                //temp es el último elemento
                temp.sig = nuevo;
            }
        }

        public void Mostrar()
        {
            Nodo temp = primero;

            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
        }

        //public void Buscar(String busqueda)
        //{
        //    Nodo temp = primero;

        //     while (temp != null)
        //     {
        //        if (temp.dato.ToLower() == busqueda.ToLower()) //ToLower convierte caracteres String a minúsculas / ToUpper convierte caracteres String a mayúsculas
        //        {
        //            Console.WriteLine("Elemento encontrado");
        //            return; //corta el bucle y evita que salgan en la consola ambos mensajes -> "Elemento encontrado/no encontrado"
        //        }
        //        temp = temp.sig;
        //     }
        //    Console.WriteLine("Elemento no encontrado");
        //}

        public void Eliminar(String busqueda)
        {
            Nodo temp = primero;
            Nodo ant = null;

            while (temp != null)
            {
                if (temp.dato.ToLower() == busqueda.ToLower()) //ToLower convierte caracteres String a minúsculas / ToUpper convierte caracteres String a mayúsculas
                {
                    //Eliminar (Descolar)
                    if (ant == null) //primero == temp (otra opción)
                    {
                        primero = temp.sig;
                        Console.WriteLine("Elemento eliminado");
                    }
                    else
                    {
                        ant.sig = temp.sig;
                        Console.WriteLine("Elemento eliminado");
                    }
                    return;
                }
                ant = temp;
                temp = temp.sig;
            }
            Console.WriteLine("Elemento no encontrado");
        }
    }
}
