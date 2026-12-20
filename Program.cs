// Console.WriteLine("Hello, World!");


// Conditions


// int attendence = 78;
// if(attendence >= 75){
//     Console.WriteLine("Eligible for exams");
// }
// else{
//     Console.WriteLine("Not Eligible");
// }

// String

// string status = (attendence>=75)?"Pass":"Detained";
// Console.WriteLine("You are "+status);

// var name = "Manav01";
// Console.WriteLine($"Hello {name}");


// loops
// for


// for(int i=1;i<=3;i++){
//     Console.WriteLine($"Attempt {i}");
// } 

// while
// var battery = 10;
// while(battery>0){
//     Console.WriteLine($"Your battery percentage is {battery}");
//     battery --;
// }

// string[] squads ={"Binary marvels","stark stack","Quantom compilers","Vibranium"};
// foreach(var squad in squads){
//     Console.WriteLine(squad);
// }

// Console.Write("Enter your name:");
// string? name= Console.ReadLine();

// Console.Write("Enter Birth year:");
// int.TryParse(Console.ReadLine(),out int birthYear);

// Console.WriteLine($"Hi(name),you are roughly{2026-birthYear} years old");

var attempt = 3;

start:
Console.Write("Enter your name: ");
string? name = Console.ReadLine();

if (string.IsNullOrWhiteSpace(name))
{
    attempt--;

    if (attempt == 0)
    {
        goto attemptCompleted;
    }
    else
    {
        Console.WriteLine($"You have {attempt} attempts remaining.");
        goto start;
    }
}

Console.Write("Enter your birth year: ");
int.TryParse(Console.ReadLine(), out int birthYear);

Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old.");

attemptCompleted:
Console.WriteLine("Program completed.");