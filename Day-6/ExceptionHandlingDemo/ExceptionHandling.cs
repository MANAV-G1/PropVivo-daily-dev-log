//class Program
//{
//    static void Main()
//    {
//        try
//        {
//            Console.Write("Enter a number to divide 100 by: ");
//            string input = Console.ReadLine();
//            int divisor = int.Parse(input); // Can throw FormatException or OverflowException

//            int result = 100 / divisor;     // Can throw DivideByZeroException
//            Console.WriteLine($"Result: {result}");

//            throw new Exception("Something is broken :(");

//        }
//        catch (FormatException ex)
//        {
//            Console.WriteLine($"Invalid input format: {ex.Message}");
//        }
//        catch (DivideByZeroException)
//        {
//            Console.WriteLine("Cannot divide by zero.");
//        }
//        catch (Exception ex) // Catch-all fallback (must come last)
//        {
//            Console.WriteLine("------------------------------------------");
//            Console.WriteLine($"Message: {ex.Message}");
//            Console.WriteLine($"StackTrace: {ex.StackTrace}");
//            Console.WriteLine($"InnerException: {ex.InnerException}");
//            Console.WriteLine("------------------------------------------");

//        }
//        finally
//        {
//            // Always executes, whether an exception occurred or not
//            Console.WriteLine("Execution attempt finished. Cleaning up resources...");
//        }
//    }
//}


//    class Program2
//    {
//        static void Main(string[] args)
//        {
//            // exception = errors that occur during execution

//            //        try     = try some code that is considered "dangerous"
//            //        catch   = catches and handles exceptions when they occur
//            //        finally = always executes regardless if exception is caught or not

//            int x;
//            int y;
//            double result;

//            try
//            {
//                Console.Write("Enter number 1: ");
//                x = Convert.ToInt32(Console.ReadLine());

//                Console.Write("Enter number 2: ");
//                y = Convert.ToInt32(Console.ReadLine());

//                result = x / y;

//                Console.WriteLine("result: " + result);
//            }
//            catch (FormatException e)
//            {
//                Console.WriteLine("Enter ONLY numbers PLEASE!");
//            }
//            catch (DivideByZeroException e)
//            {
//                Console.WriteLine("You can't divide by zero! IDIOT!");
//            }
//            catch (Exception e)
//            {
//                Console.WriteLine("Something went wrong!");
//            }
//            finally
//            {
//                Console.WriteLine("Thanks for visiting!");
//            }

//            Console.ReadKey();
//        }
//    }
//}