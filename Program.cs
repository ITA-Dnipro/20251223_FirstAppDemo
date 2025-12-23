namespace _20251223_FirstAppDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region -=-   Input data   -=-

            Console.Write("Enter first number? : ");
            string arg1 = Console.ReadLine();
            int firstNumber = int.Parse(arg1);

            Console.Write("Enter second number? : ");
            string arg2 = Console.ReadLine();
            int secondNumber = int.Parse(arg2);

            string arg2Copy = secondNumber.ToString();

            #endregion

            #region ===   Calculate   ===

            int result = firstNumber + secondNumber;

            #endregion

            #region -=#   Output data   #=-

            // інтерполяція рядків
            Console.WriteLine($"The result is: {result}");
            Console.WriteLine($"{firstNumber} + {secondNumber} = {result}");

            // форматований вивід
            Console.WriteLine("The result is: {0}", result);
            Console.WriteLine("{0} + {1} = {2}", firstNumber, secondNumber, result);

            #endregion
        }
    }
}
