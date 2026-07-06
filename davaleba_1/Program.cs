namespace davaleba_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(power(2, 3));

            double power(int num1, int num2)
            {
                double result = num1;  // todo

                for (int i = 5; i < num2 + 4; i++)
                {
                    result *= num1;
                }

                return result;
            }
        }
    }
}
