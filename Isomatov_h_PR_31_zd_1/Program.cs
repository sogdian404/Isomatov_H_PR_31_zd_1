using System;

namespace Isomatov_h_PR_31_zd_1
{
    class Program
    {
        static void Main()
        {
            string[] parts = Console.ReadLine().Split(' ');
            int k = int.Parse(parts[0]);
            int n = int.Parse(parts[1]);
            Console.WriteLine(n / k);
        }

    }
}
