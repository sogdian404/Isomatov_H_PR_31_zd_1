using System;

namespace Isomatov_h_PR_31_zd_2
{
    class Program
    {
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                string s = Console.ReadLine().ToUpper();
                bool isPal = true;
                for (int j = 0; j < s.Length / 2; j++)
                {
                    if (s[j] != s[s.Length - 1 - j])
                    {
                        isPal = false;
                        break;
                    }
                }
                Console.WriteLine(isPal ? "YES" : "NO");
            }
        }
    }
}
