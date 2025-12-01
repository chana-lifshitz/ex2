using System;

namespace ex02
{
    class Program
    {
        static void Main(string[] args)
        {
            //q1
            ArrayMaxSize.Run();
            Console.ReadLine();

            //q2
            q2.RunArrayAccessTest();
            Console.ReadLine();

            //q3
            //א
            int[] numbers = { 1, 2, 3, 4, 5 };
            Console.WriteLine("לפני החלפה: " + string.Join(", ", numbers));
            q3.Swap(numbers, 1, 3);
            Console.WriteLine("אחרי החלפה: " + string.Join(", ", numbers));

            //ב
            int x = 10;
            int y = 20;

            Console.WriteLine($"לפני: x={x}, y={y}");
            q3.Swap(ref x, ref y); 
            Console.WriteLine($"אחרי: x={x}, y={y}");

            string s1 = "Hello";
            string s2 = "World";
            q3.Swap(ref s1, ref s2);
            Console.WriteLine($"s1={s1}, s2={s2}");

            //q4
            q4.FillArray();
            q4.RunThreadsSeparate();
            q4.RunThreadsFull();
        }
    }
}
