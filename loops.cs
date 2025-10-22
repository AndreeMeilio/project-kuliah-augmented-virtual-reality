using System;

namespace LatihanLoops
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // FOR LOOP
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine("Hello World!\n");
            }

            int num = 4;
            int fac = 1;
            for (int i = num; i > 0; i--)
            {
                fac = fac * i;
            }
            Console.WriteLine(fac);

            // WHILE LOOP
            int countLoop = 0;
            while (countLoop < 100)
            {
                Console.WriteLine("Hello World! " + countLoop);
                countLoop += 1;
            }

            // DO WHILE LOOP
            int count = 0;
            do
            {
                if (count == 50)
                {
                    break;
                }
                Console.WriteLine("Hello World! " + count);
                count += 1;
            } while (count <= 100);
            
        }
    }
}