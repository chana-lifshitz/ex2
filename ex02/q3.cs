namespace ex02
{
    class q3
    {
        ///////// א'////////
        public static void Swap(int[] arr, int i, int j)
        {
            if (arr == null)
                throw new ArgumentNullException(nameof(arr));
            if (i < 0 || i >= arr.Length || j < 0 || j >= arr.Length)
                throw new ArgumentOutOfRangeException("Index מחוץ לטווח המערך");

            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        ///////// ב'////////
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    
    }
}

