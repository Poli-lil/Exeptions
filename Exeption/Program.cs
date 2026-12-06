namespace Exceptions
{
    internal class Program
    {
        static void DivideWithLog(int num1, int num2)
        {
            try
            {
                Console.WriteLine($"[LOG]: {num1 / num2}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("[LOG] DIVIDE BY ZERO");
                throw new Exception($"ZERO DIVISION: {nameof(num2)}", ex);
            }
        }

        static void Main(string[] args)
        {
            //byte b = 101; // 255 (0-255)
            //byte b2 = 157;
            //try
            //{
            //    byte result = checked((byte)(b + b2));
            //    Console.WriteLine(result);
            //}
            //catch (OverflowException ex) when (b == 100)
            //{
            //    Console.WriteLine("OVERFLOW");
            //}
            try
            {
                int num1 = Int32.Parse(Console.ReadLine());
                int num2 = Int32.Parse(Console.ReadLine());

                DivideWithLog(num1, num2);
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Wrong format!");
            }
            catch (Exception ex) when (ex.InnerException != null)
            {
                Console.WriteLine("You can't divide by zero!");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Goodbye!");
            }
        }
    }
}
