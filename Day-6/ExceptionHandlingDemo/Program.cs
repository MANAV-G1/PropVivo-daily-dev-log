// #:property PublishAot=false
using System;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using static StudentService;


// class Program
// {
// static void Main()
// {
//     try
//     {
//         Console.Write("Enter a number to divide 100 by: ");
//         string input = Console.ReadLine();
//         int divisor = int.Parse(input); // Can throw FormatException or OverflowException

//         int result = 100 / divisor;     // Can throw DivideByZeroException
//         Console.WriteLine($"Result: {result}");

//         throw new Exception("Something is broken :(");

//     }
//     catch (FormatException ex)
//     {
//         Console.WriteLine($"Invalid input format: {ex.Message}");
//     }
//     catch (DivideByZeroException)
//     {
//         Console.WriteLine("Cannot divide by zero.");
//     }
//     catch (Exception ex) // Catch-all fallback (must come last)
//     {
//         Console.WriteLine("------------------------------------------");
//         Console.WriteLine($"Message: {ex.Message}");
//         Console.WriteLine($"StackTrace: {ex.StackTrace}");
//         Console.WriteLine($"InnerException: { ex.InnerException }");
//         Console.WriteLine("------------------------------------------");

//     }
//     finally
//     {
//         // Always executes, whether an exception occurred or not
//         Console.WriteLine("Execution attempt finished. Cleaning up resources...");
//     }
// }

// 


// Generic

//     public class box <t>
//     {
//         public T value ;

//     }

//     box<int> b1 = new box<int>();
//     b1.value = 100;

//     box<string> b2 = new box<string>();
//     b2.value = "hello"
// }


// namespace Generics
// {
//     public class Program
//     {
//         static void Main()
//         {
//             // Usage
//             var intStore = new DataStore<int>();
//             intStore.Save(42); // Compile-time type safety!

//         }
//     }

//     // Generic Class Example
//     public class DataStore<T> 
//     {
//         private T _data;

//         public void Save(T item) => _data = item;
//         public T Load() => _data;
// }

// public class GenericsTest : DataStore<string>
// {
//     public GenericsTest()
//     {

//     }

// }
// }

// Deferred Execution

// List<int> numbers = new() { 10, 20, 30, 40 };

// var result = numbers.Where(n => n > 20);

// numbers.Add(50);

// foreach (var n in result)
// {
//     Console.WriteLine(n);
// }


// Immediate Execution
// List<int> numbers = new() { 10, 20, 30, 40 };

// var result = numbers.Where(n => n > 20).ToList();

// numbers.Add(50);

// foreach (var n in result)
// {
//     Console.WriteLine(n);

// }

