using System;
using System.Diagnostics;
using System.Threading;

namespace ex02
{
    internal class q4
    {
        public static int size = 50_000_000;
        public static int[] arr = new int[size];

        public static void FillArray()
        {
            for (int i = 0; i < size; i++)
                arr[i] = i;
        }

        private static long SumRange(int start, int end)
        {
            long sum = 0;
            for (int i = start; i < end; i++)
                sum += arr[i];
            return sum;
        }

        public static long RunThreadsSeparate()
        {
            Stopwatch sw = Stopwatch.StartNew();

            long sum1 = 0, sum2 = 0;

            Thread t1 = new Thread(() => sum1 = SumRange(0, size / 2));
            Thread t2 = new Thread(() => sum2 = SumRange(size / 2, size));

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            sw.Stop();
            Console.WriteLine($"גישה לאזורים שונים - זמן ריצה: {sw.ElapsedMilliseconds}ms");
            return sum1 + sum2;
        }

        public static long RunThreadsFull()
        {
            Stopwatch sw = Stopwatch.StartNew();

            long sum1 = 0, sum2 = 0;

            Thread t1 = new Thread(() => sum1 = SumRange(0, size));
            Thread t2 = new Thread(() => sum2 = SumRange(0, size));

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            sw.Stop();
            Console.WriteLine($"גישה לכל המערך - זמן ריצה: {sw.ElapsedMilliseconds}ms");
            return sum1 + sum2;
        }
    }
}
