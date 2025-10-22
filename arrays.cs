using System;
using System.Linq;

namespace LatihanArrays
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int[] nilaiMahasiswa = { 79, 75, 78, 99, 76 };

            Array.Sort(nilaiMahasiswa);

            for (int index = 0; index < nilaiMahasiswa.Length; index++)
            {
                Console.WriteLine(nilaiMahasiswa[index]);
            }

            Console.WriteLine(nilaiMahasiswa.Max());
            Console.WriteLine(nilaiMahasiswa.Min());
            Console.WriteLine(nilaiMahasiswa.Sum());
        }
    }
}