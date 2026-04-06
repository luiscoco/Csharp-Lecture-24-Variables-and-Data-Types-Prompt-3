// This program demonstrates strong typing in C#.
// Strong typing means each variable has a specific type and can only hold values of that type.

using System;

class Program
{
    static void Main(string[] args)
    {
        // Correct examples:

        // int is for whole numbers
        int age = 25;
        Console.WriteLine("Age: " + age);

        // bool is for true or false values
        bool isStudent = true;
        Console.WriteLine("Is student: " + isStudent);

        // string is for text
        string name = "Alice";
        Console.WriteLine("Name: " + name);

        // Incorrect assignments (commented out to avoid errors):

        // int wrongInt = "Hello"; // Error: You can't put text into an int variable because int is only for numbers. This would cause a type mismatch error.
        // bool wrongBool = 42; // Error: You can't put a number into a bool variable because bool is only for true or false. This would cause a type mismatch error.
        // string wrongString = false; // Error: You can't put a true/false value into a string variable directly. Strings are for text, not boolean values. This would cause a type mismatch error.
    }
}
