namespace davaleba_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool IsPrime(int num)
            {

                for (int i = 2; i < num; i++)
                {
                    if (num % i == 0)
                    {
                        return false;
                    }
                }

                return true;

            }
        }
    }
}
