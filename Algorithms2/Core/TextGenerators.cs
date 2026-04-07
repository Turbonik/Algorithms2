using System;

namespace Algorithms2.Core
{
    public static class TextGenerators
    {
        private static readonly Random Rnd = new Random();

        // -----------------------------
        //  СЛУЧАЙНАЯ СТРОКА
        // -----------------------------
        public static string RandomString(int n, int alphabet)
        {
            char[] s = new char[n];
            for (int i = 0; i < n; i++)
                s[i] = (char)('a' + Rnd.Next(alphabet));

            return new string(s) + "#"; // добавляем терминатор
        }

        // -----------------------------
        //  ХУДШИЙ СЛУЧАЙ (aaaaaa...)
        // -----------------------------
        public static string WorstCase(int n)
        {
            return new string('a', n) + "#";
        }

        // -----------------------------
        //  ЛУЧШИЙ СЛУЧАЙ (abcdef...)
        // -----------------------------
        public static string BestCase(int n)
        {
            char[] s = new char[n];
            for (int i = 0; i < n; i++)
                s[i] = (char)('a' + (i % 26));

            return new string(s) + "#";
        }
    }
}
