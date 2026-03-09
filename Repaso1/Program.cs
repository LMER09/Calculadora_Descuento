using System;
    namespace Calculadora_Descuento
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Inserte el precio");
            double precio = double.Parse(Console.ReadLine());
            Console.WriteLine("Inserte el porcentaje del descuento");
            double porDescuento = double.Parse(Console.ReadLine());

            double descuento = (porDescuento / 100) * precio;
            double precioFinal = precio - descuento;

            Console.WriteLine("Su descuento es de " + descuento);
            Console.WriteLine("Total a pagar: " + precioFinal);

            if (precioFinal > 1000)
            {
                Console.WriteLine("El precio final es mayor a 1000");
            }
            else
            {
                Console.WriteLine("El precio final es menor a 1000");
            }
            Console.ReadKey();
        }
    }
}
