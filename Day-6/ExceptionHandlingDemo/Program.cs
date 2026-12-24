//#:property PublishAot=false
using System;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using static StudentService;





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


