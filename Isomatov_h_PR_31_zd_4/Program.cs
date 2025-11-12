using System;
using System.Collections.Generic;

namespace Isomatov_h_PR_31_zd_4
{
    class Program
    {
        static void Main()
        {
            string[] lens = Console.ReadLine().Split(' ');
            string note = Console.ReadLine();
            string news = Console.ReadLine();
            string[] noteWords = note.Split(' ');
            string[] newsWords = news.Split(' ');
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (string w in newsWords)
            {
                if (!counts.ContainsKey(w)) counts[w] = 0;
                counts[w]++;
            }
            foreach (string w in noteWords)
            {
                if (counts.ContainsKey(w) && counts[w] > 0)
                {
                    counts[w]--;
                }
                else
                {
                    Console.WriteLine(w);
                    return;
                }
            }
            Console.WriteLine("GOOD NOTE");
        }
    }
}
