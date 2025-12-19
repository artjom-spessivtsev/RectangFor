namespace RectangFor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta ristküliku külje mõõdud");

            Console.WriteLine("Pikkus");
            double lenght = double.Parse(Console.ReadLine());

            Console.WriteLine("Laius");
            double witdh = double.Parse(Console.ReadLine());

            //kautada for loopi
            //pead tuleb ristküliku kujund

            int rows = (int)lenght;
            int cols = (int)witdh;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();


            }
        }
    }
}
