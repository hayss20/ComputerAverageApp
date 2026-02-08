using System;
namespace AverageGrade
{
    class ComputerAverageProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter 5 grades separated by new line:");
            int g1 = Convert.ToInt32(Console.ReadLine());
            int g2 = Convert.ToInt32(Console.ReadLine());
            int g3 = Convert.ToInt32(Console.ReadLine());
            int g4 = Convert.ToInt32(Console.ReadLine());
            int g5 = Convert.ToInt32(Console.ReadLine());
            int avg = g1 + g2 + g3 + g4 + g5;
            double avg2 = avg / 5.0;
            int ro = (int)avg2;
            Console.WriteLine("The average is " + avg2 + " and round off to " + ro);
        }
    }
}