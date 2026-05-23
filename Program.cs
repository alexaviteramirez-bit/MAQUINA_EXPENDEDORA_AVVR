namespace MAQUINA_EXPENDEDORA_AVVR
{
    internal class Program
    {
        //Los atributos de PRODUCTO son private. El Main no puede hacer producto1.inventario = 100.
        //Solo se modifican mediante Comprar() y Abastecer(), métodos que validan stock y cantidades.
        static void Main(string[] args)
        {
            PRODUCTO producto1 = new PRODUCTO("Papas Fritas", 15.50, 10);
            PRODUCTO producto2 = new PRODUCTO("Refresco Cola", 18.00, 8);
            PRODUCTO producto3 = new PRODUCTO("Galletas", 12.00, 5);
            PRODUCTO producto4 = new PRODUCTO("Sándwich", 35.00, 3);

            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\nMENU PRINCIPAL:");
                Console.WriteLine("1. Ver vitrina");
                Console.WriteLine("2. Comprar un producto");
                Console.WriteLine("3. Abastecer producto");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opcion: ");

                int opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        MostrarVitrina(producto1, producto2, producto3, producto4);
                        break;

                    case 2:
                        RealizarCompra(producto1, producto2, producto3, producto4);
                        break;

                    case 3:
                        RealizarAbastecimiento(producto1, producto2, producto3, producto4);
                        break;

                    case 4:
                        continuar = false;
                        Console.WriteLine("Gracias por usar la maquina expendedora");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida. Intente de nuevo");
                        break;
                }
            }
        }

        static void MostrarVitrina(PRODUCTO p1, PRODUCTO p2, PRODUCTO p3, PRODUCTO p4)
        {
            Console.WriteLine("\nVITRINA DE PRODUCTOS");
            Console.WriteLine("{0,-20} {1,-10} {2,-10}", "Producto", "Precio", "Stock");
            Console.WriteLine(p1.MostrarVitrina());
            Console.WriteLine(p2.MostrarVitrina());
            Console.WriteLine(p3.MostrarVitrina());
            Console.WriteLine(p4.MostrarVitrina());
        }

        static void RealizarCompra(PRODUCTO p1, PRODUCTO p2, PRODUCTO p3, PRODUCTO p4)
        {
            MostrarVitrina(p1, p2, p3, p4);
            Console.Write("\nSeleccione el numero del producto (1-4): ");
            int seleccion = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ingrese la cantidad que desea comprar: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            switch (seleccion)
            {
                case 1:
                    p1.Comprar(cantidad);
                    break;
                case 2:
                    p2.Comprar(cantidad);
                    break;
                case 3:
                    p3.Comprar(cantidad);
                    break;
                case 4:
                    p4.Comprar(cantidad);
                    break;
                default:
                    Console.WriteLine("Producto no valido");
                    break;
            }
        }

        static void RealizarAbastecimiento(PRODUCTO p1, PRODUCTO p2, PRODUCTO p3, PRODUCTO p4)
        {
            MostrarVitrina(p1, p2, p3, p4);
            Console.Write("\nSeleccione el numero del producto a abastecer (1-4): ");
            int seleccion = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ingrese la cantidad a agregar: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            switch (seleccion)
            {
                case 1:
                    p1.Abastecer(cantidad);
                    break;
                case 2:
                    p2.Abastecer(cantidad);
                    break;
                case 3:
                    p3.Abastecer(cantidad);
                    break;
                case 4:
                    p4.Abastecer(cantidad);
                    break;
                default:
                    Console.WriteLine("Producto no valido");
                    break;
            }
        }
    }
}