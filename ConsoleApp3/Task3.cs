namespace ConsoleApp3;

public class Task3
{
    public  void Age(int age)
    {
        if (age < 13)
        {
            Console.WriteLine("Child");
        }


        else if (age > 13 && age <= 19)
        {
            Console.WriteLine("Teenager");
        }

        if (age >= 30)
        {
            Console.WriteLine("Adult");
        }

    }
}