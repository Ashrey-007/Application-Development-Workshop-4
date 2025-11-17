using System;
using Task_1;

class Program
{
    static void Main()
    {
        // Creating first student object
        Student s1 = new Student();
        s1.name = "Ashrey";
        s1.age = 22;
        s1.address = "Biratnagar";
        
        // Creating second student object
        Student s2 = new Student();
        s2.name = "Anjal";
        s2.age = 20;
        s2.address = "Itahari";
        
        // Displaying fields of first object
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        Console.WriteLine();
        
        // Displaying fields of second object
        Console.WriteLine("Student 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        Console.WriteLine();
        
        // Displaying static field
        Console.WriteLine("College Name: " + Student.collegeName);
    }
}