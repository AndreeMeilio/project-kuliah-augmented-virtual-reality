using System;

namespace LatihanConditional
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int grade = 82;

            // IF ELSE IF 
            if (grade >= 0 && grade < 75)
            {
                Console.WriteLine("Try Again");
            }
            else if (grade >= 75 && grade < 85)
            {
                Console.WriteLine("Congrats");
            }
            else if (grade >= 85 && grade <= 100)
            {
                Console.WriteLine("Amazing Work");
            }
            else
            {
                Console.WriteLine("You\'re outside the system brother");
            }

            // IF TERNARY
            bool isEvenNumber = grade % 2 == 0 ? true : false;
            Console.WriteLine(isEvenNumber);

            // SWITCH CASE
            switch (grade % 2)
            {
                case 0:
                    Console.WriteLine("Even");
                    break;
                case 1:
                    Console.WriteLine("Odd");
                    break;
                default:
                    Console.WriteLine("Ini default");
                    break;
            }

            return;
        }
    }
}