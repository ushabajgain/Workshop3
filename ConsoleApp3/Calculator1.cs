namespace ConsoleApp3;

public class Calculator1
{
    public int Add(int a, int b)
    {
        Console.WriteLine(a + b);
        return a + b;
    }

    public int Sub(int a, int b)
    {
        Console.WriteLine(a - b);
        return a - b;
    }

    public int Mul(int a, int b)
    {
        Console.WriteLine(a * b);
        return a * b;
    }

    public int Div(int a, int b)
    {
        if (b != 0)
            Console.WriteLine("Quotient: " + ((double)a / b));
        else
            Console.WriteLine("Error");
        return a / b;
    }
    
    public void OddEvenFinder(int number)
    {
        string result = (number % 2 == 0) ? "Even" : "Odd";
        Console.WriteLine(result);
    }
    
        

}







