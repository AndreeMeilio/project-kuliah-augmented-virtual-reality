using System;

namespace LatihanOperator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Arithmetic Operator
            int tinggi = 30;
            int lebar = 10;

            int luas = tinggi * lebar;
            Console.WriteLine(luas);

            //Relational Operator
            bool isTinggiLebihBesar = (tinggi > lebar);
            Console.WriteLine(isTinggiLebihBesar);

            //Logical Operator
            bool isTinggiLebihBesarDanLuasLebihDari100 = (isTinggiLebihBesar && luas > 100);
            Console.WriteLine(isTinggiLebihBesarDanLuasLebihDari100);

            //Bitwise Operator 
            int bitwiseExample = tinggi & lebar;
            Console.WriteLine(bitwiseExample);

            return;
        }
    }
}