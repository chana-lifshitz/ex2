using System;

namespace ex02
{
    public static class ArrayMaxSize
    {
        public static void Run()
        {
            Console.WriteLine("בדיקת גודל מקסימלי של מערך int[]...");

            long low = 0;
            long high = 1;

            while (high < int.MaxValue)
            {
                try
                {
                    int[] arr = new int[high];
                    low = high;
                    high *= 2;

                    if (high > int.MaxValue)
                        high = int.MaxValue;
                }
                catch (OutOfMemoryException)
                {
                    break;
                }
            }

            while (low + 1 < high)
            {
                long mid = (low + high) / 2;

                try
                {
                    int[] arr = new int[mid];
                    low = mid;
                }
                catch (OutOfMemoryException)
                {
                    high = mid;
                }
            }

            Console.WriteLine($"הגודל המקסימלי שניתן להקצות הוא: {low}");
        }
    }
}
