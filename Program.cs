namespace _1217_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 12, 5, 4, 2 };

            Console.WriteLine(LinearSearch(arr,12));
        }

        static int LinearSearch (int[] arr, int target)
        {
            for (int i = 0;i < arr.Length;i++)
            {
                if (arr[i] == target)
                {
                    return i;
                }
            }
            return -1;

        }
    }
}
