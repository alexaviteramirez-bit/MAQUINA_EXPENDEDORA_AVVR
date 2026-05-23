using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAQUINA_EXPENDEDORA_AVVR
{
    // PRECIO (double):
    //Elegí double porque el precio de un producto puede tener centavos.
    //Por ejemplo: Papas Fritas cuesta $15.50, no $15 exactamente.
    //double me permite manejar montos como $12.99, $35.50, etc. 
    //INVENTARIO (int):
    //Elegí int porque las piezas de un producto son números enteros.
    //No puedo tener 2.5 papas fritas o 3.7 refrescos.
    //El inventario solo puede ser 0, 1, 2, 3, etc. Por eso uso int.


    internal class PRODUCTO
    {
        private string nombre;
        private double precio;
        private int inventario;

        public PRODUCTO(string nombreInicial, double precioInicial, int inventarioInicial)
        {
            nombre = nombreInicial;
            precio = precioInicial;
            inventario = inventarioInicial;
        }

        public string ObtenerNombre()
        {
            return nombre;
        }

        public double ObtenerPrecio()
        {
            return precio;
        }

        public int ObtenerInventario()
        {
            return inventario;
        }

        public bool Comprar(int cantidadSolicitada)
        {

            if (cantidadSolicitada <= 0)
            {
                Console.WriteLine("ERROR: La cantidad debe ser mayor a cero.");
                return false;
            }

            if (cantidadSolicitada > inventario)
            {
                Console.WriteLine("No hay suficiente stock de " + nombre + " Disponible: " + inventario + " piezas.");
                return false;
            }

            double totalCobro = precio * cantidadSolicitada;
            inventario = inventario - cantidadSolicitada;
            Console.WriteLine("Venta exitosa! " + cantidadSolicitada + " " + nombre);
            Console.WriteLine("Total a pagar: $" + totalCobro);
            return true;
        }

        public void Abastecer(int cantidadAgregar)
        {
            if (cantidadAgregar <= 0)
            {
                Console.WriteLine("ERROR: La cantidad a abastecer debe ser mayor a cero.");
                return;
            }

            inventario = inventario + cantidadAgregar;
            Console.WriteLine("Abastecimiento exitoso! Se agregaron " + cantidadAgregar + " unidades de: " + nombre);
            Console.WriteLine("Inventario actual: " + inventario + " piezas");
        }

        public string MostrarVitrina()
        {
            string stockEstatus;

            if (inventario > 0)
            {
                stockEstatus = inventario + " disponibles";
            }
            else
            {
                stockEstatus = "AGOTADO";
            }

            return string.Format("{0,-20} ${1,-9} {2,-10}", nombre, precio, stockEstatus);
            //esto era menos necesario pero también usé string.Format("{0,-20} ${1,-9} {2,-10}", nombre, precio, stockEstatus)
            //Para alinear los textos en columnas y que la vitrina sea fácil de leer. si no todo queda desalineado por sus tamaños de texto diferente
        }


    }
}
