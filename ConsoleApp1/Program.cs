namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            int[] arr = { 3, 5, 11 };

            Console.WriteLine("Enter The Number");
            int.TryParse(Console.ReadLine(), out int Reasult);
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (Reasult > arr[i])
                {
                    Console.WriteLine(arr[i]);
                    count++;
                }
                else
                {
                    count = 0;
                }
            }











            #endregion
        }
    }
}
