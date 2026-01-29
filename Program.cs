using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Influenza Bio-Surveillance Simulator ---");
        double totalPop = GetValidInput("Enter the community population: ");
        double spreadRate = GetValidInput("Enter the spread factor (Rate of infection): ");
        int duration = (int)GetValidInput("Enter the number of days to simulate: ");

        RunInfluenzaSim(totalPop, spreadRate, duration);
    }

    static double GetValidInput(string message)
    {
        Console.Write(message);
        double result;
        while (!double.TryParse(Console.ReadLine(), out result) || result < 0)
        {
            Console.WriteLine("Invalid entry. Please enter a positive number.");
            Console.Write(message);
        }
        return result;
    }

    static void RunInfluenzaSim(double pop, double factor, int days)
    {
        double infectedCount = 1; 
        Console.WriteLine("\n--- Daily Surveillance Report ---");
        for (int i = 1; i <= days; i++)
        {
            infectedCount *= factor;
            if (infectedCount > pop) infectedCount = pop;
            Console.WriteLine($"Day {i}: {Math.Round(infectedCount)} people infected.");
            if (infectedCount >= pop) break;
        }
        Console.WriteLine("\nSimulation Complete.");
    }
}
