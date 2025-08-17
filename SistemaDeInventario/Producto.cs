using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeInventario
{
    public class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Cantidad { get; set; }
        
        List<Producto> lista = new List<Producto>();

        public Producto() { }
        public Producto(string nombre, double precio, int cantidad)
        {
            Nombre = nombre;
            Precio = precio;
            Cantidad = cantidad;
        }

        public void Mostrar()
        {
            Console.WriteLine("*** Lista de productos ***");
            foreach (Producto productos in lista)
            {
                Console.WriteLine($"Nombre Producto: {productos.Nombre} - Precio: {productos.Precio} - Cantidad: {productos.Cantidad}");
            }
        }

    }
}
