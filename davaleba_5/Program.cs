namespace davaleba_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Powerer(int num, int pow)   
            {
                if (pow == 1)
                {
                    return num;
                }

                return num * Powerer(num, pow - 1);
            }
        }
    }
}
