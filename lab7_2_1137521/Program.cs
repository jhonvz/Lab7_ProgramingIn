using System;

namespace lab7_2_1137521
{
    class Program
    {
        static int x = 0, y = 0;
        static void Main(string[] args)
        {
            bool salir = false;
            do
            {

                Console.WriteLine("la ubicacion del personaje es " + x + ", " + y);
                Console.WriteLine("seleccione una opcion");
                Console.WriteLine("a sube");
                Console.WriteLine("b baja");
                Console.WriteLine("c izquierda");
                Console.WriteLine("d derecha");
                Console.WriteLine("e salir");
                switch (Console.ReadLine().ToLower().Trim(' '))
                {
                    case "a":
                        moverhaciaarriba();
                        break;
                    case "b":
                        moverhaciaabajo();
                        break;
                    case "c":
                        moverhaciizquierda();
                        break;
                    case "d":
                        moverhaciaderecha();
                        break;
                    case "e":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("ha seleccionado una opcion no listada");
                        break;
                }
                Console.Clear();

            } while (!salir);
        }

        public static void moverhaciaarriba()
        {
            y++;
        }
        public static void moverhaciaabajo()
        {
            y--;
        }
        public static void moverhaciaderecha()
        {
            x++;
        }
        public static void moverhaciizquierda()
        {
            x--;
        }



    }
}
