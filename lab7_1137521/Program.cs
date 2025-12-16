using System;

namespace lab7_1137521
{
    class Program
    {
        static void Main(string[] args)
        #region
       
        {
            double numero1 =0, numero2 = 0; 
            Console.WriteLine("laboratorio No 7");
            Console.WriteLine("ingrese una de las siguientes opciones");
            Console.WriteLine("a. calcular el area de un triangulo");
            Console.WriteLine("b. calcular el area de un cuadrado;");
            Console.WriteLine("c. calcular el area de un rectangulo");
            Console.WriteLine("d. calcular el area de un circulo");
            switch(Console.ReadLine().ToLower().Trim(' '))
            {
                case "a":
                ejercicioa_1:
                    Console.WriteLine("ingrese la base del triangulo");
                    try
                    {
                        numero1  = Convert.ToDouble(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("el valor ingresado no es un numero");
                        goto ejercicioa_1;
                    }
                ejercicioa_2:
                    Console.WriteLine("ingrese la altura del triangulo");
                    try
                    {
                        numero2 = Convert.ToDouble(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("el valor ingresado no es un numero");
                        goto ejercicioa_2;
                    }
                    Console.WriteLine("el area del triangulo es: " +
                        obtenerareatriangulo(numero1, numero2));
                    break;
                        
                case "b":
                ejerciciob_1:
                    Console.WriteLine("ingrese un lado del cuadrado");
                    try
                    {
                        numero1 = Convert.ToDouble(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("el valor ingresado no es un numero");
                        goto ejerciciob_1;
                    }
                    Console.WriteLine("el area del cuadrado es: " +
                        obtenerareacuadrado(numero1));
                    break;
                    
                case "c":
                ejercicioc_1:
                    Console.WriteLine("ingrese la base del rectangulo");
                    try
                    {
                        numero1 = Convert.ToDouble(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("el valor ingresado no es un numero");
                        goto ejercicioc_1;
                    }
                ejercicioc_2:
                    Console.WriteLine("ingrese la altura del rectangulo");
                    try
                    {
                        numero2 = Convert.ToDouble(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("el valor ingresado no es un numero");
                        goto ejercicioc_2;
                    }
                    Console.WriteLine("el area del rectangulo es: " +
                        obtenerarearectangulo(numero1, numero2));
                    break;
                case "d":
                ejerciciod_1:
                    Console.WriteLine("ingrese el radio del circulo");
                    try
                    {
                        numero1 = Convert.ToDouble(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("el valor ingresado no es un numero");
                        goto ejerciciob_1;
                    }
                    Console.WriteLine("el area del circulo es: " +
                        obtenerarearecirculo(numero1));
                    break;
                default:
                    Console.WriteLine("ha seleccionado una opcion no valida");
                    break;
            }
            #endregion
        }

        public static double obtenerareatriangulo(double base_, double altura)
        {
            double resultado = 0;
            resultado = (base_ * altura)/2;
            return resultado;
        }
        public static double obtenerareacuadrado(double lado)
        {
            double resultado = 0;
            resultado = Math.Pow(lado, 2);
            return resultado;
        }
        public static double obtenerarearectangulo(double base_, double altura)
        {
            double resultado = 0;
            resultado = (base_ * altura);
            return resultado;
        }
        public static double obtenerarearecirculo(double radio)
        {
            double resultado = 0;
            resultado = Math.PI * Math.Pow(radio, 2);
            return resultado;
        }
    }
}
