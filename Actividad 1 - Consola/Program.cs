using System;

namespace helloworld
{
    class Programa
    {
        static void Main(String[] args)
        {
            //declaración de variables
            String nombre;
            String edad;
            String nacimiento;
            String carrera;


            //mensajes que se veran en la consola
            Console.WriteLine("Bienvenidos a UMI/Universidad Coppel");
            Console.WriteLine("Ingresa los datos solicitados");

            Console.WriteLine("Ingresa tu nombre completo:");
            nombre=Console.ReadLine();

            Console.WriteLine("Ingresa tu edad:");
            edad=Console.ReadLine();

            Console.WriteLine("Ingresa tu fecha de nacimiento:");
            nacimiento=Console.ReadLine();

            Console.WriteLine("Ingresa la carrera deseada:");
            carrera=Console.ReadLine();

            //mensaje que imprimirá los datos que se ingresaron
            Console.WriteLine("Gracias " + nombre + " por formar parte de UMI/Universidad Coppel, " + "Bienvenido a la carrera " + carrera);

        }
    }
}
