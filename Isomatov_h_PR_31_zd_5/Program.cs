using System;
using System.IO;
using System.Linq;
namespace Isomatov_h_PR_31_zd_5
{
    class Program
    {
        static void Main()
        {
            string[] lines = File.ReadAllLines("input.txt");
            string[] firstline = lines[0].Split();
            int N = int.Parse(firstline[0]);
            int C = int.Parse(firstline[1]);
            int totalPhones = 0;
            for (int i = 1; i<=N;i++)
            {
                int voters = int.Parse(lines[i]);
                int needed = voters / 2 + 1;
                totalPhones += needed;
            }
            File.WriteAllText("output.txt", (totalPhones * C).ToString());
        }
    }
}
