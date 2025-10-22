using System;
using System.Linq;

namespace LatihanOops
{
    public class Program
    {
        class Person
        {
            private string id;
            public static string name;
            public static int age;

            // public Person(string _name, int _age)
            // {
            //     id = 0;
            //     name = _name;
            //     age = _age;
            // }

            public static void GetName()
            {
                Console.WriteLine(name);
                Console.WriteLine(age);
            }
        }

        public static void Main(string[] args)
        {
            // Person person1 = new Person("Andree", 21);

            // person1.GetName();

            // Person person2 = new Person("Icarus", 31);
            // person2.GetName();

            Person.name = "Andree";
            Person.age = 21;
            Person.GetName();
        }
    }
}