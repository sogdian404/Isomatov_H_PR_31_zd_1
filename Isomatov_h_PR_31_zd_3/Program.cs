using System;
using System.Collections.Generic;
namespace Isomatov_h_PR_31_zd_3
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            string[] parts = Console.ReadLine().Split(' ');
            List<Tuple<int, int>> balls = new List<Tuple<int, int>>();
            for (int i = 0; i < 2 * n; i++)
            {
                balls.Add(new Tuple<int, int>(int.Parse(parts[i]), i + 1));
            }
            balls.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            for (int i = 0; i < n; i++)
            {
                int idx1 = balls[2 * i].Item2;
                int dia1 = balls[2 * i].Item1;
                int idx2 = balls[2 * i + 1].Item2;
                int dia2 = balls[2 * i + 1].Item1;
                if (dia1 > dia2)
                {
                    Console.WriteLine(idx1 + " " + idx2);
                }
                else
                {
                    Console.WriteLine(idx2 + " " + idx1);
                }
            }
        }
    }
}
