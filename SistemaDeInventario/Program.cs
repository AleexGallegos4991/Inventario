using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeInventario
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto producto = new Producto();
            producto.Menu();
            Console.ReadKey();
        }
    }
}
