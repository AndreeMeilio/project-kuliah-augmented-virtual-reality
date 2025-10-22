using System;
using System.Linq;

namespace LatihanVariables {
    class Program {
        static void Main(string[] args) {

            int myNum = 20;
            long myLongNum = 12l;
            byte myByteNum = 12;

            float myFloatNum = 41.12f;
            double myDoubleNum = 130391.13d;

            char grade = 'A';
            bool doesItPassed = true;
            string firstName = "Icarus";
            string lastName = "Augustus";

            string fullName = firstName + " " + lastName;

            Console.WriteLine(fullName);

            // STRINGS METHOD
            Console.WriteLine(fullName.Length);
            Console.WriteLine(fullName.IndexOf("A"));
            Console.WriteLine(fullName.ElementAt(0));

            return;   
        }
    }
}