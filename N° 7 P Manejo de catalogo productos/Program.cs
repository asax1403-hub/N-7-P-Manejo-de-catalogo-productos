using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using N__7_P_Manejo_de_catalogo_productos.Clases;

namespace N__7_P_Manejo_de_catalogo_productos
{
    /// <summary>
    /// ASA
    /// 10/03/2026
    /// Este es mi programa principal y al momento de iniciarlo va a poner los datos
    /// correspondientes
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Producto[] productos = new Producto[5];
            int contador = 0;
            int opcion;

            do
            {
                Console.WriteLine("Meú");
                Console.WriteLine("1.Agregar producto");
                Console.WriteLine("2.Mostrar productos");
                Console.WriteLine("3.Consultar producto más caro");
                Console.WriteLine("4.Consultar producto con mayor stock");
                Console.WriteLine("5.Obtener valor total del inventario");
                Console.WriteLine("6.Salir");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        if (contador < productos.Length)
                        {
                            Producto p = new Producto();

                            Console.Write("Código: ");
                            p.Codigo = int.Parse(Console.ReadLine());

                            Console.Write("Nombre: ");
                            p.Nombre = Console.ReadLine();

                            Console.Write("Precio: ");
                            p.Precio = double.Parse(Console.ReadLine());

                            Console.Write("Stock: ");
                            p.Stock = int.Parse(Console.ReadLine());

                            productos[contador] = p;
                            contador++;

                            Console.WriteLine("Producto agregado.");
                        }
                        else
                        {
                            Console.WriteLine("El arreglo de productos está lleno.");
                        }
                        break;

                    case 2:
                        Console.WriteLine("------Lista de producto");
                        for (int i = 0; i < contador; i++)
                        {
                            Console.WriteLine("Código: " + productos[i].Codigo);
                            Console.WriteLine("Nombre: " + productos[i].Nombre);
                            Console.WriteLine("Precio: " + productos[i].Precio);
                            Console.WriteLine("Stock: " + productos[i].Stock);
                          
                        }
                        break;

                    case 3:
                        if (contador > 0)
                        {
                            Producto caro = productos[0];

                            for (int i = 1; i < contador; i++)
                            {
                                if (productos[i].Precio > caro.Precio)
                                {
                                    caro = productos[i];
                                }
                            }

                            Console.WriteLine("Producto más caro:");
                            Console.WriteLine(caro.Nombre + " - Precio: " + caro.Precio);
                        }
                        else
                        {
                            Console.WriteLine("No hay productos registrados.");
                        }
                        break;

                    case 4:
                        if (contador > 0)
                        {
                            Producto mayorStock = productos[0];

                            for (int i = 1; i < contador; i++)
                            {
                                if (productos[i].Stock > mayorStock.Stock)
                                {
                                    mayorStock = productos[i];
                                }
                            }

                            Console.WriteLine("Producto con mayor stock:");
                            Console.WriteLine(mayorStock.Nombre + " - Stock: " + mayorStock.Stock);
                        }
                        else
                        {
                            Console.WriteLine("No hay productos registrados.");
                        }
                        break;

                    case 5:
                        double total = 0;

                        for (int i = 0; i < contador; i++)
                        {
                            total += productos[i].Precio * productos[i].Stock;
                        }

                        Console.WriteLine("Valor total del inventario: " + total);
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 6);
        }
    }
}

