// See https://aka.ms/new-console-template for more information

using Microsoft.VisualBasic.CompilerServices;

namespace ConsoleApp3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Calculator1 calculator = new Calculator1();
            calculator.Add(10, 5);
            calculator.Sub(10, 5);
            calculator.Mul(10, 5);
            calculator.Div(10, 5);
            calculator.Div(10, 0);

            calculator.OddEvenFinder(10);
            calculator.OddEvenFinder(7);

            NullOperations nulloperation = new NullOperations();
            nulloperation.PerformNullChecks();

            Task3 task3 = new Task3();
            task3.Age(18);
            
           Task4 task4 = new Task4();
           task4.Week();
           
           Task5.SumFrom1ToN();
           Task5.PrintNumbersWithWhileLoop();
           Task5.SumArrayElements();
           
           Task6.ConvertToInteger();
           Task6.CheckPassword();
        }
    }


    

}


        
        
        
    
    
    


