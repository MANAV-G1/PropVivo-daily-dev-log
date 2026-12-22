using Microsoft.VisualBasic;
using System.Globalization;
using System.Net;
using System.Reflection.PortableExecutable;
using static System.Net.Mime.MediaTypeNames;


//iflyable p1 = new warrior();
//iflyable p2 = new mage();

//p1.Attack();
//p2.Attack();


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


//Year_cal 

//var attempt = 3;

//start:
//Console.Write("Enter your name: ");
//string? name = Console.ReadLine();

//if (string.IsNullOrWhiteSpace(name))
//{
//    attempt--;

//    if (attempt == 0)
//    {
//        goto attemptCompleted;
//    }
//    else
//    {
//        Console.WriteLine($"You have {attempt} attempts remaining.");
//        goto start;
//    }
//}

//Console.Write("Enter your birth year: ");
//int.TryParse(Console.ReadLine(), out int birthYear);

//Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old.");

//attemptCompleted:
//Console.WriteLine("Program completed.");






//string firstname, lastname;
//int age;
//string purpose;
//int visitors;
//int unit_no;
//DateTime in_time, out_time;
//bool status;

//void entry()
//{
//    status = true;
//    DateTime in_time = DateTime.Now;
//    Console.WriteLine($"Entered at {in_time}");
//}

//void leaving()
//{
//    status = false;
//    DateTime out_time = DateTime.Now;
//    Console.WriteLine($"Exited at {out_time}");
//}

//void inputname()
//{
//    int attempt1 = 3, attempt2 = 3;
//start:
//    Console.WriteLine("Enter Your First Name: ");
//    string? firstname = Console.ReadLine();

//    if (string.IsNullOrEmpty(firstname))
//    {
//        attempt1--;
//        if (attempt1 <= 0)
//        {
//            Console.WriteLine("You are out of attempts");
//        }
//        else
//        {
//            Console.WriteLine($"You have {attempt1} attempts");
//            goto start;
//        }
//    }
//    else
//    {
//        Console.WriteLine($"Visitor's First name is {firstname} ");
//    }
//    Console.WriteLine("Enter Your Last Name: ");
//    string? lastname = Console.ReadLine();
//    if (string.IsNullOrEmpty(lastname))
//    {
//        attempt2--;
//        if (attempt2 <= 0)
//        {
//            Console.WriteLine("You are out of attempts");
//        }
//        else
//        {
//            Console.WriteLine($"You have {attempt2} attempts");
//            goto start;
//        }
//    }
//    else
//    {
//        Console.WriteLine($"Visitor's last name is {lastname} ");
//    }
//}

//void cal_age()
//{
//    Console.Write("Enter your age: ");
//    int current_age;
//    int.TryParse(Console.ReadLine(), out current_age);
//    if (current_age > 0)
//    {
//        age = current_age;
//        Console.WriteLine($"Your age is: {age}");
//    }
//    else
//    {
//        Console.WriteLine("Please enter Positive age");
//    }

//}

//void cal_visitor()
//{

//year:
//    Console.Write("Enter your number of visitor: ");
//    int visitors;
//    int.TryParse(Console.ReadLine(), out visitors);
//    if (visitors > 0)
//    {
//        Console.WriteLine($"total number of visitors are:{visitors}");
//    }
//    else
//    {
//        Console.WriteLine("Please enter Positive number");
//    }
//}
//void cal_purpose()
//{
//    var attempt3 = 1;
//start:
//    Console.WriteLine("Enter Purpose of visit: ");
//    string? name = Console.ReadLine();
//    if (string.IsNullOrEmpty(name))
//    {
//        attempt3--;
//        if (attempt3 == 0)
//        {
//            Console.WriteLine($"The purpose of visit can't be empty Please reattempt ");
//            goto start;
//        }
//        else
//        {
//            Console.WriteLine($"you have {attempt3} attempt remain to write a valid purpose.");
//        }
//        goto start;
//    }
//    purpose = name;
//}

//void cal_unit_no()
//{
//start:
//    Console.WriteLine("Enter owner's Unit number");
//    int.TryParse(Console.ReadLine(), out int unit_no);
//    while (unit_no <= 0)
//    {
//        Console.WriteLine("Invalid input");
//        goto start;
//    }
//}

//Console.WriteLine("Welcome to Binary Marvels Society!");
//entry();
//inputname();
//cal_age();
//cal_purpose();
//cal_unit_no();
//cal_visitor();
//leaving();


//void CalPurpose()
//{
//    for (int attempt = 1; attempt <= 3; attempt++)
//    {
//        Console.WriteLine("Enter Purpose of visit: ");
//        string? name = Console.ReadLine();

//        if (string.IsNullOrWhiteSpace(name))
//        {
//            Console.WriteLine($"Invalid purpose. {3 - attempt} attempts remaining.");
//        }
//        else
//        {
//            purpose = name;
//            Console.WriteLine("Purpose saved successfully!");
//            return;
//        }
//    }

//    Console.WriteLine("Maximum attempts reached.");
//}




//iflyable p1 = new warrior();
//iflyable p2 = new mage();

//p1.Attack();
//p2.Attack();

//oops
//inheritance



//public interface iflyable
//{
//    void Attack();
//}
//public class charachter : iflyable
//{
//    public string Name;
//    public int Health;
//    public int level;

//    public virtual void Attack()
//    {
//        Console.WriteLine("Char attack.");
//    }
//}

//public class warrior : charachter
//{

//    public override void Attack()
//    {

//        Console.WriteLine("Warrior attacks with sword");
//    }
//}

//public class mage : charachter
//{
//    public override void Attack()
//    {
//        Console.WriteLine("Mage attacks with magic ");
//    }
//}



//Array




//int[] marks = new int[4];

//marks[0] = 60;
//marks[1] = 70;
//marks[2] = 80;
//marks[3] = 90;


//int[] marks =   [60, 70, 80, 90 ];


//for (int i = 0; i < marks.Length; i++)
//{
//    Console.WriteLine($"First Student marks  {i}: {marks[i]}");
//}
//Console.WriteLine($"Total Student : {marks.Length}");


//int[] prices = { 450, 120, 890, 300 };


////Array.Sort(prices);

////Array.Reverse( prices );

//foreach (int price in prices)
//{
//    Console.WriteLine($"the prices are : {price}");
//}


////highest among price 
//Array.Sort(prices);
//Array.Reverse(prices);
//Console.WriteLine($"the highest price is : {prices[0]}");

////MInimus among price

//Console.WriteLine($"the lowes is : {prices[prices.Length]}");



//List

//var cities = new List<string> { "Jaipur", "Delhi", "Mumbai" };
//Console.WriteLine($"Total cities : {cities.Count}");

//foreach ( var c in cities)
//{
//    Console.WriteLine($"{c}" );
//}

//cities.Add("Surat");
//cities.Remove("Delhi");

//Console.WriteLine("The cities after alteration are ");

//foreach (var c in cities)
//{
//    Console.WriteLine($"{c}");
//}



//Dictionary


//var StudentScores = new Dictionary<string, int>
//{
//    {"MANAV",100 },
//    {"Lav",98 },
//    {"Nihal",50 }
//};

//foreach (var S in StudentScores)
//{
//    //Console.WriteLine($"{S}");
//    Console.WriteLine($"{S.Key}:{(S.Value)}%");
//}


debugging
int a = 15;
int b = 5;
int c = 10;

int result = a + b * c;

Console.WriteLine(result);