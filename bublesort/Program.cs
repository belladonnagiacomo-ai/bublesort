namespace bublesort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 67, 12, 41, 18, 54, 36, 90, 99, 1, 91 };
            int a = 0;
            for(int i = 0; i < array.Length; i++)
            {
               for(int j = 0; j < array.Length - 1- i; j++)
               {
                    if( array[j] > array[j + 1])
                    {
                        a = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = a;
                    }
               }
                Console.WriteLine(array[i]);
            }


        }
    }
}
