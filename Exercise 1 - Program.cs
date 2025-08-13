internal class Program
{
    private static void Main(string[] args)
    {
        EX01();
        EX02();
        EX03();
        EX04();
        EX05();
        EX06();
        EX07();
        EX08();
        EX09();
        EX10();
    }
    static void EX01()
    {
        //1.to Add / Sum Two Numbers.
        Console.WriteLine("Enter your first number ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter your second number ");
        int num2 = Convert.ToInt32(Console.ReadLine());
        int sumtotal = num1 + num2;
        Console.WriteLine($"Answer:{sumtotal}");
    }
    static void EX02()
    {
        //2. to Swap Values of Two Variables.
        Console.WriteLine("a = ");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("b = ");
        int b = Convert.ToInt32(Console.ReadLine());
        int draft = a;
        a = b;
        b = draft;
        Console.WriteLine($"a = {a}, b = {b}");
    }
    static void EX03()
    {
        //3.to Multiply two Floating Point Numbers
        Console.WriteLine("Enter your first number ");
        double num1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter your second number ");
        double num2 = Convert.ToDouble(Console.ReadLine());
        double multiply = num1 * num2;
        Console.WriteLine($"Answer:{multiply}");
    }
    static void EX04()
    {
        //4. to convert feet to meter
        Console.WriteLine("Enter your length of feet: ");
        double feet = Convert.ToDouble(Console.ReadLine());
        double meters = feet * 0.3048;
        Console.WriteLine($"Answer:{meters}");
    }
    static void EX05()
    {
        //5. to convert Celsius to Fahrenheit and vice versa
        Console.WriteLine("Celsius to Fahrenheit [0] or Fahrenheit to Celsius [1]?");
        string a = Console.ReadLine();
        if (a == "0")
        {
            Console.WriteLine("Enter temperature in Celsius: ");
            double cel = Convert.ToDouble(Console.ReadLine());
            double fah = cel * 9 / 5;
            Console.WriteLine($"Answer:{fah}");
        }
        else if (a == "1")
        {
            Console.WriteLine("Enter temperature in Fahrenheit: ");
            double fah1 = Convert.ToDouble(Console.ReadLine());
            double cel1 = fah1 * 5 / 9;
            Console.WriteLine($"Answer:{cel1}");
        }
        else         
        {
            Console.WriteLine("Invalid input. Please enter 0 or 1.");
        }
    static void EX06()
    {
        //6. to find the size of various data types
        Console.WriteLine("Size of int: " + sizeof(int) + " bytes");
        Console.WriteLine("Size of float: " + sizeof(float) + " bytes");
        Console.WriteLine("Size of double: " + sizeof(double) + " bytes");
        Console.WriteLine("Size of char: " + sizeof(char) + " bytes");
        Console.WriteLine("Size of long: " + sizeof(long) + " bytes");
        Console.WriteLine("Size of bool: " + sizeof(bool) + " bytes");
    }
    static void EX07()
    {
        //7. to Print ASCII Value (tip: read character, print number of this char)
        Console.WriteLine("Enter a character: ");
        char ch = Console.ReadKey().KeyChar;
        int asciiValue = (int)ch;
        Console.WriteLine($"\nThe AsciiValue is {asciiValue}");
    }
    static void EX08()
    {
        //8. to Calculate Area of Circle
        Console.WriteLine("Enter the radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());
        double area = Math.PI * radius * radius;
        Console.WriteLine($"Answer: {area}");
    }
    static void EX09()
    {
        //9. to Calculate Area of Square
        Console.WriteLine("Enter the side of the square: ");
        double side = Convert.ToDouble(Console.ReadLine());
        double area = side*side;
        Console.WriteLine($"Answer: {area}");
    }
    static void EX10()
    {
        //10. to convert days to years, weeks and days
        Console.WriteLine("Enter total number of days: ");
        int totalDays = Convert.ToInt32(Console.ReadLine());
        int years = totalDays / 365;
        int remainingDays = totalDays % 365;
        int months = remainingDays / 30;
        remainingDays = remainingDays % 30;
        int weeks = remainingDays / 7;
        remainingDays = remainingDays % 7;
        int days = remainingDays;
        Console.WriteLine($"Answer: {days} days, {months} months, {weeks} weeks, , {years} years");
    }
}