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

        public void Agregar()
        {
            Console.WriteLine("\n*** Agregar Producto ***");
            Console.Write("Introduce el nombre del producto: ");
            Nombre = Console.ReadLine();
            Console.Write("Introduce el precio: ");
            Precio = double.Parse(Console.ReadLine());
            Console.Write("Introduce la cantidad: ");
            Cantidad = int.Parse(Console.ReadLine());
            Producto producto = new Producto(Nombre, Precio, Cantidad);
            lista.Add(producto);
            Console.WriteLine("Producto agregado correctamente!\n");
        }
        public void Eliminar()
        {
            Console.WriteLine("\n *** Eliminar Producto ***");
            Console.Write("Introduce el nombre del producto a eliminar: ");
            string productoEliminar = Console.ReadLine();
            Producto productoEncontrado = lista
                .FirstOrDefault(c => c.Nombre.Equals(productoEliminar, StringComparison.OrdinalIgnoreCase));

            if (productoEncontrado != null)
            {
                lista.Remove(productoEncontrado);
                Console.WriteLine($"Producto '{productoEncontrado.Nombre}' eliminado.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
        public void Modificar()
        {
            Console.WriteLine("\n *** Modificar Producto ***");
            Console.Write("Introduce el nombre del producto a modificar: ");
            string productoModificar = Console.ReadLine();
            Producto productoEncontrado = lista
                .FirstOrDefault(c => c.Nombre.Equals(productoModificar, StringComparison.OrdinalIgnoreCase));

            if (productoEncontrado != null)
            {
                Console.WriteLine($"Producto encontrado: {productoEncontrado.Nombre} - Precio: {productoEncontrado.Precio} - Cantidad: {productoEncontrado.Cantidad}");
                Console.Write("Introduce el nombre del producto a modificar: ");
                Nombre = Console.ReadLine();
                Console.Write("Introduce el precio: ");
                Precio = double.Parse(Console.ReadLine());
                Console.Write("Introduce la cantidad: ");
                Cantidad = int.Parse(Console.ReadLine());
                productoEncontrado.Nombre = Nombre;
                productoEncontrado.Precio = Precio;
                productoEncontrado.Cantidad = Cantidad;
                Console.WriteLine($"Producto actualizado: {productoEncontrado.Nombre} - Precio: {productoEncontrado.Precio} - Cantidad: {productoEncontrado.Cantidad}");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }
}
