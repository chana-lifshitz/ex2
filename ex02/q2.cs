namespace ex02
{
    internal class q2
    {
        public static void RunArrayAccessTest()
        {
            int size = 50_000_000;
            int[] arr = new int[size];

            for (int i = 0; i < size; i++)
                arr[i] = i;

            var sw1 = System.Diagnostics.Stopwatch.StartNew();
            long sum1 = 0;
            for (int i = 0; i < size; i++)
                sum1 += arr[i];
            sw1.Stop();

            int step = 1000;
            var sw2 = System.Diagnostics.Stopwatch.StartNew();
            long sum2 = 0;
            for (int i = 0; i < size; i += step)
                sum2 += arr[i];
            sw2.Stop();

            Console.WriteLine($"גישה רציפה: {sw1.ElapsedMilliseconds}ms");
            Console.WriteLine($"גישה מרוחקת: {sw2.ElapsedMilliseconds}ms");
        }
    }
}
